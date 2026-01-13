using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GUI_Extensions
{
    [RequireComponent(typeof(Selectable))]
    public class KeyPressEvent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        public Key Key;
        public bool OnButtonDown = true;
        public bool CallIfHighlighted = true;
        public bool CallIfSelected = false;
        [Space]
        public UnityEvent OnKeyPress = new();

        Selectable _selectable;

        bool _isHovering;
        bool _isSelected;

        private void Start()
        {
            _selectable = GetComponent<Selectable>();
        }

        private void Update()
        {
            if(_selectable != null && !_selectable.interactable) return;

            if (KeyPressed(_isHovering, CallIfHighlighted) || KeyPressed(_isSelected, CallIfSelected))
                OnKeyPress.Invoke();

            ResetWasPressedOver();
        }

        bool _wasPressedOver;
        bool KeyPressed(bool buttonState, bool callOnButtonState)
        {
            if (Keyboard.current == null) return false;
            if (Key == Key.None) return false;
            if (!callOnButtonState) return false;
            if (!buttonState && callOnButtonState) return false;

            bool callEvent = false;

            if (Keyboard.current[Key].wasPressedThisFrame)
            {
                _wasPressedOver = true;

                if (OnButtonDown)
                    callEvent = true;
            }
            if (Keyboard.current[Key].wasReleasedThisFrame)
            {
                if (!OnButtonDown && _wasPressedOver)
                    callEvent = true;
            }

            return callEvent;
        }

        void ResetWasPressedOver()
        {
            if (Keyboard.current == null) return;
            if (Key == Key.None) return;
            if (Keyboard.current[Key].wasReleasedThisFrame)
                _wasPressedOver = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovering = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovering = false;
        }

        public void OnSelect(BaseEventData eventData)
        {
            _isSelected = true;
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _isSelected = false;
        }
    }
}
