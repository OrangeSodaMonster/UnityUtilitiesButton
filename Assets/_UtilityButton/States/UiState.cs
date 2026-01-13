using System;
using System.Collections;
using UnityEngine;

namespace GUI_Extensions
{
    [Flags]
    public enum States
    {
        None = 0,
        Normal = 1,
        Highlighted = 2,
        Pressed = 4,
        RightPressed = 8,
        MiddlePressed = 16,
        Selected = 32,
        Disabled = 64,

        Default = (Normal | Highlighted | Pressed | RightPressed | MiddlePressed | Selected | Disabled) & ~RightPressed & ~MiddlePressed,
    }
    [RequireComponent(typeof(GUI_Extensions_PointerState))]
    public abstract class UiState : MonoBehaviour
    {
        [SerializeField] States supportedStates = GUI_Extensions.States.Default;
        public States SupportedStates => supportedStates;

        public bool HighlightOverSelected = false;
        [Tooltip("Will differentiate pressed state between mouse buttons (Right/Middle Click Selects must be true in main button component)")]
        public bool DifferentiateMouseButtons = false;

        protected PossibleElementStates _currentState;
        public PossibleElementStates CurrentState { get => _currentState; }
        protected PossibleElementStates _lastState;
        public PossibleElementStates LastState { get => _lastState; }

        protected GUI_Extensions_PointerState _pointerState;
        protected PointerAndButtonStates _states;

        protected virtual void Start()
        {
            _currentState = PossibleElementStates.Normal;
            _lastState = PossibleElementStates.Normal;

            _pointerState = GetComponent<GUI_Extensions_PointerState>();
            _states = _pointerState.States;
            _states.OnChangedState.AddListener(CallState);            
        }
       

        protected void CallState()
        {
            PossibleElementStates state = PickState();

            if (state == PossibleElementStates.Disabled && supportedStates.HasFlag(GUI_Extensions.States.Disabled))
            {
                OnDisabled();
            }
            else if (state == PossibleElementStates.Selected && supportedStates.HasFlag(GUI_Extensions.States.Selected))
            {
                OnSelected();
            }
            else if (state == PossibleElementStates.Highlighted && supportedStates.HasFlag(GUI_Extensions.States.Highlighted))
            {
                OnHighlight();
            }
            else if (state == PossibleElementStates.Pressed && supportedStates.HasFlag(GUI_Extensions.States.Pressed))
            {
                OnPress();
            }
            else if (state == PossibleElementStates.RightPressed && supportedStates.HasFlag(GUI_Extensions.States.RightPressed))
            {
                OnRightPress();
            }
            else if (state == PossibleElementStates.MiddlePressed && supportedStates.HasFlag(GUI_Extensions.States.MiddlePressed))
            {
                OnMiddlePress();
            }
            else if (state == PossibleElementStates.Normal && _lastState != PossibleElementStates.Normal && supportedStates.HasFlag(GUI_Extensions.States.Normal))
            {
                OnNormal();
            }
        }

        protected abstract void OnNormal();
        protected abstract void OnHighlight();
        protected abstract void OnPress();
        protected abstract void OnRightPress();
        protected abstract void OnMiddlePress();
        protected abstract void OnSelected();
        protected abstract void OnDisabled();

        protected PossibleElementStates PickState()
        {
            _lastState = _currentState;

            if (HighlightOverSelected)
                return PickStateHighlightedPriority();
            else
                return PickStateDefaultPriority();
        }

        PossibleElementStates PickStateDefaultPriority()
        {
            PossibleElementStates currentState = PossibleElementStates.Normal;

            if (_states.IsDisabled)
            {
                currentState = PossibleElementStates.Disabled;
            }
            else if (_states.IsMiddlePressed && DifferentiateMouseButtons)
            {
                currentState = PossibleElementStates.MiddlePressed;
            }
            else if (_states.IsRightPressed && DifferentiateMouseButtons)
            {
                currentState = PossibleElementStates.RightPressed;
            }
            else if (_states.IsLeftPressed ||
                _states.IsMiddlePressed && !DifferentiateMouseButtons ||
                _states.IsRightPressed && !DifferentiateMouseButtons)
            {
                currentState = PossibleElementStates.Pressed;
            }
            else if (_states.IsSelected)
            {
                currentState = PossibleElementStates.Selected;
            }
            else if (_states.IsHover && !_states.WasSelectedThisFrame)
            {
                currentState = PossibleElementStates.Highlighted;
            }

            _currentState = currentState;
            return currentState;
        }

        PossibleElementStates PickStateHighlightedPriority()
        {
            PossibleElementStates currentState = PossibleElementStates.Normal;

            if (_states.IsDisabled)
            {
                currentState = PossibleElementStates.Disabled;
            }
            else if (_states.IsMiddlePressed && DifferentiateMouseButtons)
            {
                currentState = PossibleElementStates.MiddlePressed;
            }
            else if (_states.IsRightPressed && DifferentiateMouseButtons)
            {
                currentState = PossibleElementStates.RightPressed;
            }
            else if (_states.IsLeftPressed)
            {
                currentState = PossibleElementStates.Pressed;
            }
            else if (_states.IsHover)
            {
                currentState = PossibleElementStates.Highlighted;
            }
            else if (_states.IsSelected)
            {
                currentState = PossibleElementStates.Selected;
            }

            _currentState = currentState;
            return currentState;
        }
    }
}