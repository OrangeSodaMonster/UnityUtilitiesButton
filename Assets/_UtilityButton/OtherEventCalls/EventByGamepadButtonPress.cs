using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GUI_Extensions
{
    [RequireComponent(typeof(ButtonExtended))]
    public class EventByGamepadButtonPress : MonoBehaviour
    {
        [SerializeField] GamepadButton gamepadButton;
        [SerializeField] bool onButtonDown = true;
        [SerializeField] bool callIfHighlighed = false;
        [SerializeField] bool callIfSelected = true;
        public UnityEvent OnGamepadButtonPress = new();

        ButtonExtended _button;

        private void Awake()
        {
            _button = GetComponent<ButtonExtended>();
        }

        private void Update()
        {
            if (ButtonPressed(_button.States.IsHover, callIfHighlighed) || ButtonPressed(_button.States.IsSelected, callIfSelected))
                OnGamepadButtonPress.Invoke();

            ResetWasPressedOver();
        }

        bool _wasPressedOver;
        bool ButtonPressed(bool buttonState, bool callOnButtonState)
        {
            if (Gamepad.current == null) return false;
            if (!callOnButtonState) return false;
            if (!buttonState && callOnButtonState) return false;

            bool callEvent = false;

            if (Gamepad.current[gamepadButton].wasPressedThisFrame)
            {
                _wasPressedOver = true;

                if (onButtonDown)
                    callEvent = true;
            }
            if (Gamepad.current[gamepadButton].wasReleasedThisFrame)
            {
                if (!onButtonDown && _wasPressedOver)
                    callEvent = true;
            }

            return callEvent;
        }

        void ResetWasPressedOver()
        {
            if (Gamepad.current == null) return;
            if (Gamepad.current[gamepadButton].wasReleasedThisFrame)
                _wasPressedOver = false;
        }
    }
}
