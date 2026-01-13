using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace GUI_Extensions
{
    [RequireComponent(typeof(ButtonExtended))]
    public class ModKeysEvent : MonoBehaviour
    {
        public MouseButtons MouseButtons = MouseButtons.Left;
        [SerializeField] ModKeys modKeys;
        public bool OnButtonDown = true;
        [Space]
        [Tooltip("Will call the master event referent to the single click event for mouse button, just as a non mod click would")]
        public MasterEventCategory CallOnMaster;
        public UnityEvent OnModKeyClick = new();

        ButtonExtended _button;

        private void Awake()
        {
            _button = GetComponent<ButtonExtended>();
        }

        private void Start()
        {
            if (MouseButtons.HasFlag(MouseButtons.Left))
                _button.ModKeysInUse_Left.Add(modKeys);
            if (MouseButtons.HasFlag(MouseButtons.Right))
                _button.ModKeysInUse_Right.Add(modKeys);
            if (MouseButtons.HasFlag(MouseButtons.Middle))
                _button.ModKeysInUse_Middle.Add(modKeys);            
        }

        public void ChangeModKeys(ModKeys newModKeys)
        {
            if (MouseButtons.HasFlag(MouseButtons.Left) && _button.ModKeysInUse_Left.Contains(modKeys))
            {
                _button.ModKeysInUse_Left.Remove(modKeys);
                _button.ModKeysInUse_Left.Add(newModKeys);                
            }                
            if (MouseButtons.HasFlag(MouseButtons.Right) && _button.ModKeysInUse_Right.Contains(modKeys))
            {
                _button.ModKeysInUse_Right.Remove(modKeys);
                _button.ModKeysInUse_Right.Add(newModKeys);
            }
            if (MouseButtons.HasFlag(MouseButtons.Middle) && _button.ModKeysInUse_Middle.Contains(modKeys))
            {
                _button.ModKeysInUse_Middle.Remove(modKeys);
                _button.ModKeysInUse_Middle.Add(newModKeys);
            }

            modKeys = newModKeys;
        }

        bool pressedOver = false;
        private void Update()
        {
            if (_button == null) return;   

            if (pressedOver)
                Debug.Log("WasPressedOver");

            if (OnButtonDown)
            {
                if (MouseButtons.HasFlag(MouseButtons.Left) && _button.States.WasLeftPressedThisFrame && CheckModKeyCombination(modKeys))
                {
                    CallEvent();
                    CallMasterEvent(MouseButton.Left);
                }
                else if (MouseButtons.HasFlag(MouseButtons.Right) && _button.States.WasRightPressedThisFrame && CheckModKeyCombination(modKeys))
                {
                    CallEvent();
                    CallMasterEvent(MouseButton.Right);
                }
                else if (MouseButtons.HasFlag(MouseButtons.Middle) && _button.States.WasMiddlePressedThisFrame && CheckModKeyCombination(modKeys))
                {
                    CallEvent();
                    CallMasterEvent(MouseButton.Middle);
                }                
            }
            else if (pressedOver)
            {
                if (MouseButtons.HasFlag(MouseButtons.Left) && _button.States.WasLeftReleasedThisFrame && CheckModKeyCombination(modKeys))
                {
                    CallEvent();
                    CallMasterEvent(MouseButton.Left);
                }
                else if (MouseButtons.HasFlag(MouseButtons.Right) && _button.States.WasRightReleasedThisFrame && CheckModKeyCombination(modKeys))
                {
                    CallEvent();
                    CallMasterEvent(MouseButton.Right);
                }
                else if (MouseButtons.HasFlag(MouseButtons.Middle) && _button.States.WasMiddleReleasedThisFrame && CheckModKeyCombination(modKeys))
                {
                    CallEvent();
                    CallMasterEvent(MouseButton.Middle);
                }
            }

            if (MouseButtons.HasFlag(MouseButtons.Left))
            {
                if (_button.States.WasLeftPressedThisFrame)
                    pressedOver = true;
                else if (_button.States.WasLeftReleasedThisFrame)
                    pressedOver = false;
            }
            if (MouseButtons.HasFlag(MouseButtons.Right))
            {
                if (_button.States.WasRightPressedThisFrame)
                    pressedOver = true;
                else if (_button.States.WasRightReleasedThisFrame)
                    pressedOver = false;
            }
            if (MouseButtons.HasFlag(MouseButtons.Middle))
            {
                if (_button.States.WasMiddlePressedThisFrame)
                    pressedOver = true;
                else if (_button.States.WasMiddleReleasedThisFrame)
                    pressedOver = false;
            }
        }

        void CallEvent()
        {
            OnModKeyClick.Invoke();
        }

        void CallMasterEvent(MouseButton button)
        {
            if (CallOnMaster == MasterEventCategory.None) return;
            if (_button.MasterScript == null) return;

            _button.MasterScript.CallEvent(button, ClickType.SingleClick, CallOnMaster);

            OnModKeyClick.Invoke();
        }

        static public bool CheckModKeyCombination(ModKeys keys)
        {
            if (Keyboard.current == null) return false;

            bool leftShift = Keyboard.current.leftShiftKey.isPressed;
            bool rightShift = Keyboard.current.rightShiftKey.isPressed;
            bool shift = leftShift || rightShift;

            bool leftCtrl = Keyboard.current.leftCtrlKey.isPressed;
            bool rightCtrl = Keyboard.current.rightCtrlKey.isPressed;
            bool ctrl = leftCtrl || rightCtrl;

            bool leftAlt = Keyboard.current.leftAltKey.isPressed;
            bool rightAlt = Keyboard.current.rightAltKey.isPressed;
            bool alt = leftAlt || rightAlt;


            bool shiftKeys = true;
            if (leftShift != keys.HasFlag(ModKeys.LeftShift)) shiftKeys = false;
            if (rightShift != keys.HasFlag(ModKeys.RightShift)) shiftKeys = false;
            if (shift && keys.HasFlag(ModKeys.Shift)) shiftKeys = true;

            bool ctrlKeys = true;
            if (leftCtrl != keys.HasFlag(ModKeys.LeftCtrl)) ctrlKeys = false;
            if (rightCtrl != keys.HasFlag(ModKeys.RightCtrl)) ctrlKeys = false;
            if (ctrl && keys.HasFlag(ModKeys.Ctrl)) ctrlKeys = true;

            bool altKeys = true;
            if (leftAlt != keys.HasFlag(ModKeys.LeftAlt)) altKeys = false;
            if (rightAlt != keys.HasFlag(ModKeys.RightAlt)) altKeys = false;
            if (alt && keys.HasFlag(ModKeys.Alt)) altKeys = true;

            return shiftKeys && ctrlKeys && altKeys;
        }
    }
}