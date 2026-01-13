using GUI_Extensions;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GUI_Extensions
{
    [RequireComponent(typeof(Selectable))]
    public class GUI_Extensions_PointerState : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler,
        ISelectHandler, IDeselectHandler
    {

        //PointerStates
        protected PointerAndButtonStates _states = new();
        public PointerAndButtonStates States { get => _states; }

        protected PointerAndButtonStates _previousButtonStates = new();
        public PointerAndButtonStates PreviousButtonStates { get => _previousButtonStates; }

        [HideInInspector] public Selectable Selectable;

        [HideInInspector] public UnityEvent OnLeftReleased = new();
        [HideInInspector] public UnityEvent OnLeftPressed = new();
        [HideInInspector] public UnityEvent OnRightReleased = new();
        [HideInInspector] public UnityEvent OnRightPressed = new();
        [HideInInspector] public UnityEvent OnMiddleReleased = new();
        [HideInInspector] public UnityEvent OnMiddlePressed = new();
        [HideInInspector] public UnityEvent<MouseButton> OnButtonPressed = new();
        [HideInInspector] public UnityEvent<MouseButton> OnButtonReleased = new();
        [HideInInspector] public UnityEvent OnEnterHover = new();
        [HideInInspector] public UnityEvent OnExitHover = new();
        [HideInInspector] public UnityEvent OnSelect = new();
        [HideInInspector] public UnityEvent OnDeselect = new();
        [HideInInspector] public UnityEvent OnDisableInteraction = new();
        [HideInInspector] public UnityEvent OnEnableInteraction = new();
        [HideInInspector] public UnityEvent OnNormalize = new();        
                
        // internal use
        [NonSerialized] InputAction _leftClickAction;

        private void OnEnable()
        {
            _leftClickAction = InputSystem.actions.FindAction("Submit");
            _leftClickAction?.Enable();
        }
        private void OnDisable()
        {
            _leftClickAction?.Disable();
        }

        protected virtual void Start()
        {
            Selectable = GetComponent<Selectable>();
        }

        protected virtual void Update()
        {
            SetDisabled();
            SetNormal();
            InputActionDealer();
            CheckButtonStateChanges();
        }

        private void LateUpdate()
        {
            ResetFrameValues();
        }

        private void ResetFrameValues()
        {
            _states.WasLeftPressedThisFrame = false;
            _states.WasLeftReleasedThisFrame = false;

            _states.WasRightPressedThisFrame = false;
            _states.WasRightReleasedThisFrame = false;

            _states.WasMiddlePressedThisFrame = false;
            _states.WasMiddleReleasedThisFrame = false;

            _states.EnteredHoverThisFrame = false;
            _states.ExitedHoverThisFrame = false;

            _states.WasSelectedThisFrame = false;
            _states.WasSelectedThisFrame = false;

            _states.WasEnabledThisFrame = false;
            _states.WasDisabledThisFrame = false;

            _states.WasNormalizedThisFrame = false;
        }

        void InputActionDealer()
        {
            if (GUI_Extensions_Master.Instance == null)
                ClickInputActionDealer(_leftClickAction, LeftDown, LeftUp);
            else
                ClickInputActionDealer(GUI_Extensions_Master.s_LeftClickAction, LeftDown, LeftUp);
            ClickInputActionDealer(GUI_Extensions_Master.s_RightClickAction, RightDown, RightUp);
            ClickInputActionDealer(GUI_Extensions_Master.s_MiddleClickAction, MiddleDown, MiddleUp);

            void ClickInputActionDealer(InputAction inputAction, Action clickDown, Action clickUp)
            {
                if (!Selectable.interactable) return;
                if (EventSystem.current.currentSelectedGameObject != gameObject) return;
                if (inputAction == null) return;

                if (inputAction.WasPressedThisFrame())
                {
                    clickDown();
                }
                else if (inputAction.WasReleasedThisFrame())
                {
                    clickUp();
                }
            }
        }

        void CheckButtonStateChanges()
        {
            bool hasChanged = false;

            if (_states.IsHover != _previousButtonStates.IsHover)
                hasChanged = true;

            if (_states.IsLeftPressed != _previousButtonStates.IsLeftPressed)
                hasChanged = true;

            if (_states.IsRightPressed != _previousButtonStates.IsRightPressed)
                hasChanged = true;

            if (_states.IsMiddlePressed != _previousButtonStates.IsMiddlePressed)
                hasChanged = true;

            if (_states.IsSelected != _previousButtonStates.IsSelected)
                hasChanged = true;

            if (_states.IsDisabled != _previousButtonStates.IsDisabled)
                hasChanged = true;

            if (_states.IsNormal != _previousButtonStates.IsNormal)
                hasChanged = true;

            // Don't call changes when is and was disabled
            if (_states.IsDisabled && _previousButtonStates.IsDisabled)
                hasChanged = false;

            if (hasChanged)
            {
                _states.OnChangedState.Invoke();
            }

            SetPreviousStates();

            void SetPreviousStates()
            {
                _previousButtonStates.IsLeftPressed = _states.IsLeftPressed;
                _previousButtonStates.WasLeftPressedThisFrame = _states.WasLeftPressedThisFrame; 
                _previousButtonStates.WasLeftReleasedThisFrame = _states.WasLeftReleasedThisFrame; 
                
                _previousButtonStates.IsRightPressed = _states.IsRightPressed; 
                _previousButtonStates.WasRightPressedThisFrame = _states.WasRightPressedThisFrame; 
                _previousButtonStates.WasRightReleasedThisFrame = _states.WasRightReleasedThisFrame; 
                
                _previousButtonStates.IsMiddlePressed = _states.IsMiddlePressed; 
                _previousButtonStates.WasMiddlePressedThisFrame = _states.WasMiddlePressedThisFrame; 
                _previousButtonStates.WasMiddleReleasedThisFrame = _states.WasMiddleReleasedThisFrame; 
                                
                _previousButtonStates.IsHover = _states.IsHover; 
                _previousButtonStates.EnteredHoverThisFrame = _states.EnteredHoverThisFrame; 
                _previousButtonStates.ExitedHoverThisFrame = _states.ExitedHoverThisFrame; 
                
                _previousButtonStates.IsSelected = _states.IsSelected; 
                _previousButtonStates.WasSelectedThisFrame = _states.WasSelectedThisFrame; 
                _previousButtonStates.WasDeselectedThisFrame = _states.WasDeselectedThisFrame; 
                
                _previousButtonStates.IsDisabled = _states.IsDisabled; 
                _previousButtonStates.WasDisabledThisFrame = _states.WasDisabledThisFrame; 
                _previousButtonStates.WasEnabledThisFrame = _states.WasEnabledThisFrame; 
                
                _previousButtonStates.IsNormal = _states.IsNormal; 
                _previousButtonStates.WasNormalizedThisFrame = _states.WasNormalizedThisFrame; 

            }
        }

        void SetDisabled()
        {
            _states.IsDisabled = !Selectable.interactable;

            if (_states.IsDisabled != _previousButtonStates.IsDisabled)
            {
                if (_states.IsDisabled)
                {
                    _states.WasDisabledThisFrame = true;
                    OnDisableInteraction.Invoke();
                }
                else
                {
                    _states.WasEnabledThisFrame = true;
                    OnEnableInteraction.Invoke();
                }
            }
        }

        void SetNormal()
        {
            if (!_states.IsPressed && !_states.IsHover && !_states.IsSelected && !_states.IsDisabled)
                _states.IsNormal = true;

            if (_states.IsNormal && !_previousButtonStates.IsNormal)
            {
                _states.WasNormalizedThisFrame = true;
                OnNormalize.Invoke();
            }
        }

        public void OnPointerDown(PointerEventData pointerData)
        {
            if (!Selectable.interactable) return;

            if (pointerData.button == PointerEventData.InputButton.Left)
            {
                LeftDown();
            }
            else if (pointerData.button == PointerEventData.InputButton.Right)
            {
                RightDown();
            }
            else if (pointerData.button == PointerEventData.InputButton.Middle)
            {
                MiddleDown();
            }
        }

        protected void LeftDown()
        {
            _states.IsLeftPressed = true;
            _states.WasLeftPressedThisFrame = true;
            OnLeftPressed.Invoke();
            OnButtonPressed.Invoke(MouseButton.Left);
        }
        protected void RightDown()
        {
            _states.IsRightPressed = true;
            _states.WasRightPressedThisFrame = true;
            OnRightPressed.Invoke();
            OnButtonPressed.Invoke(MouseButton.Right);
        }
        protected void MiddleDown()
        {
            _states.IsMiddlePressed = true;
            _states.WasMiddlePressedThisFrame = true;
            OnMiddlePressed.Invoke();
            OnButtonPressed.Invoke(MouseButton.Middle);
        }

        public void OnPointerUp(PointerEventData pointerData)
        {
            if (!Selectable.interactable) return;

            if (pointerData.button == PointerEventData.InputButton.Left)
            {
                LeftUp();
            }
            else if (pointerData.button == PointerEventData.InputButton.Right)
            {
                RightUp();
            }
            else if (pointerData.button == PointerEventData.InputButton.Middle)
            {
                MiddleUp();
            }
        }
        protected void LeftUp()
        {
            _states.IsLeftPressed = false;
            _states.WasLeftReleasedThisFrame = true;
            OnLeftReleased.Invoke();
            OnButtonReleased.Invoke(MouseButton.Left);
        }
        protected void RightUp()
        {
            _states.IsRightPressed = false;
            _states.WasRightReleasedThisFrame = true;
            OnRightReleased.Invoke();
            OnButtonReleased.Invoke(MouseButton.Right);
        }
        protected void MiddleUp()
        {
            _states.IsMiddlePressed = false;
            _states.WasMiddleReleasedThisFrame = true;
            OnMiddleReleased.Invoke();
            OnButtonReleased.Invoke(MouseButton.Middle);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!Selectable.interactable) return;

            _states.IsHover = true;
            _states.EnteredHoverThisFrame = true;
            OnEnterHover.Invoke();
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            if (!Selectable.interactable) return;

            _states.IsHover = false;
            _states.ExitedHoverThisFrame = true;
            OnExitHover.Invoke();
        }

        void ISelectHandler.OnSelect(BaseEventData eventData)
        {
            _states.IsSelected = true;
            _states.WasSelectedThisFrame = true;
            OnSelect.Invoke();
        }

        void IDeselectHandler.OnDeselect(BaseEventData eventData)
        {
            _states.IsSelected = false;
            _states.WasDeselectedThisFrame = true;
            OnDeselect.Invoke();
        }
    }
}
