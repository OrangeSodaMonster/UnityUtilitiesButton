using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GUI_Extensions
{
    [RequireComponent(typeof(Selectable))]
    public class InputActionEvent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        public string ActionName = "";
        public bool OnButtonDown = true;
        public bool CallIfHighlighted = true;
        public bool CallIfSelected = false;
        [Space]
        public UnityEvent OnActionPerformed = new();

        InputAction _action;
        Selectable _selectable;
        bool _isHovering;
        bool _isSelected;       

        private void OnEnable()
        {
            _action = InputSystem.actions.FindAction(ActionName);
            _action?.Enable();

            if (_action == null) Debug.LogWarning("Input Action not found",gameObject);
        }
        private void OnDisable()
        {
            _action?.Disable();
        }

        private void Start()
        {
            _selectable = GetComponent<Selectable>();
        }

        private void Update()
        {
            if (_selectable != null && !_selectable.interactable) return;

            if (ActionPerformed(_isHovering, CallIfHighlighted) || ActionPerformed(_isSelected, CallIfSelected))
                OnActionPerformed.Invoke();

            ResetWasPressedOver();
        }

        bool _wasPressedOver;
        bool ActionPerformed(bool buttonState, bool callOnButtonState)
        {
            if (ActionName == "") return false;
            if (_action == null) return false;            
            if (!callOnButtonState) return false;        
            if (!buttonState && callOnButtonState) return false;

            bool callEvent = false;

            if (_action.WasPressedThisFrame())
            {
                _wasPressedOver = true;

                if(OnButtonDown)
                    callEvent = true;
            }
            if (_action.WasReleasedThisFrame())
            {
                if(!OnButtonDown && _wasPressedOver)
                    callEvent = true;
            }

            return callEvent;
        }

        void ResetWasPressedOver()
        {
            if (_action == null) return;
            if (_action.WasReleasedThisFrame())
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

