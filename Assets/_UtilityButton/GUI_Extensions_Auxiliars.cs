using System;
using UnityEngine;
using UnityEngine.Events;

namespace GUI_Extensions
{
    [Flags]
    public enum PointerInteraction
    {
        LeftClick = 1,
        LeftClick_Double = 4,
        LeftClick_Hold = 2,

        RightClick = 8,
        RightClick_Double = 32,
        RightClick_Hold = 16,

        MiddleClick = 64,
        MiddleClick_Double = 256,
        MiddleClick_Hold = 128,

        Hover = 512,
        Select = 1024,
        Disable = 2048,
        Normalize = 4096,

        HoverDisabled = 8192,
        ClickDisabled = 16384,

        Everything = -1,
    }

    [Flags]
    public enum ClickTypes
    {
        None = 0,
        SingleClick = 1,
        DoubleClick = 2,
        HoldClick = 4,

        Everything = -1,
    }

    public enum ClickType
    {
        SingleClick = 1,
        DoubleClick = 2,
        HoldClick = 3,
    }

    public class ClickState
    {
        public bool IsPointerDown;
        public bool IsPointerDownThisFrame;
        public bool IsPointerUpThisFrame;

        public float PointerDownHoldingTime;

        public bool WasClicked;
        public float TimeSinceWasClicked;        

        public bool CalledClick;
        public float CalledClickTimer;
    }

    [Serializable]
    public class PointerAndButtonStates
    {
        public bool IsLeftPressed;
        public bool WasLeftPressedThisFrame;
        public bool WasLeftReleasedThisFrame;

        public bool IsRightPressed;
        public bool WasRightPressedThisFrame;
        public bool WasRightReleasedThisFrame;

        public bool IsMiddlePressed;
        public bool WasMiddlePressedThisFrame;
        public bool WasMiddleReleasedThisFrame;

        public bool IsPressed => IsLeftPressed || IsRightPressed || IsMiddlePressed;

        public bool IsHover;
        public bool EnteredHoverThisFrame;
        public bool ExitedHoverThisFrame;

        public bool IsSelected;
        public bool WasSelectedThisFrame;
        public bool WasDeselectedThisFrame;

        public bool IsDisabled;
        public bool WasDisabledThisFrame;
        public bool WasEnabledThisFrame;

        public bool IsNormal;
        public bool WasNormalizedThisFrame;

        public UnityEvent OnChangedState = new();
    }

    public enum PossibleElementStates
    {
        Normal = 0,
        Highlighted = 1,
        Pressed = 2,
        RightPressed = 3,
        MiddlePressed = 4,
        Selected = 5,
        Disabled = 6,
    }

    [Serializable]
    public enum MouseButton
    {
        Left = 0,
        Right = 1,
        Middle = 2,
    }
    [Flags]
    public enum MouseButtons
    {
        None = 0,
        Left = 1,
        Middle = 2,
        Right = 4,

        Everything = -1,
    }

    [Serializable]
    public class MouseClick
    {
        [HideInInspector] public MouseButton Button;

        public ClickTypes ClickTypes = ClickTypes.SingleClick;

        [Tooltip("Only possible without hold events for this button")]
        public bool OnButtonDown = true;
        [Tooltip("What type of events in the Master Script should be called")]
        public MasterEventCategory CallClickOnMaster = MasterEventCategory.None;
        public UnityEvent OnClick = new();

        [Tooltip("What type of events in the Master Script should be called")]
        public MasterEventCategory CallDoubleClickOnMaster = MasterEventCategory.None;
        [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")]
        public float CustomDoubleClickInterval = 0;
        public UnityEvent OnDoubleClick = new();

        [Tooltip("What type of events in the Master Script should be called")]
        public MasterEventCategory CallHoldOnMaster = MasterEventCategory.None;
        [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")]
        public float CustomHoldDuration = 0;
        public UnityEvent OnHoldClick = new();
    }

    [Serializable]
    public enum DecimalSeparator
    {
        Dot = 0,
        Comma = 1,
        Auto = 2,
    }

    [Flags]
    public enum ModKeys
    {
        None = 0,

        LeftShift = 1,
        RightShift = 2,
        Shift = LeftShift | RightShift,

        LeftCtrl = 4,
        RightCtrl = 8,
        Ctrl = LeftCtrl | RightCtrl,

        LeftAlt = 16,
        RightAlt = 32,
        Alt = LeftAlt | RightAlt,

        Everything = Shift | Alt | Ctrl,
    }
}