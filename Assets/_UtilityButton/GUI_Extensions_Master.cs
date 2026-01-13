using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace GUI_Extensions
{
    public class GUI_Extensions_Master : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 1)] float defaultDoubleClickInterval = 0.35f;
        public float DefaultDoubleClickInterval => defaultDoubleClickInterval;
        [SerializeField, Range(0.2f, 10)] float defaultHoldDuration = 0.8f;
        public float DefaultHoldDuration => defaultHoldDuration; 
        [Tooltip("If true, clicking in non-selectable objects will not deselect the current selected object")]
        public bool SelectedObjectSticks = true;
        [Tooltip("The name of the input action that will act like a left click in the button")]
        [SerializeField] string leftClickInputAction = "Submit";
        public string LeftClickInputAction => leftClickInputAction;
        [Tooltip("The name of the input action that will act like a right click in the button")]
        [SerializeField] string rightClickInputAction = "Cancel";
        public string RightClickInputAction => rightClickInputAction;
        [Tooltip("The name of the input action that will act like a left click in the button")]
        [SerializeField] string middleClickInputAction = "";
        public string MiddleClickInputAction => middleClickInputAction;

        [Tooltip("Click types that can call Universal Events")]
        public PointerInteraction Interactions = PointerInteraction.LeftClick | PointerInteraction.Hover;

        public MasterEvents LeftClickEvents;
        public MasterEvents DoubleLeftClickEvents;
        public MasterEvents HoldLeftEvents;

        public MasterEvents RightClickEvents;
        public MasterEvents DoubleRightClickEvents;
        public MasterEvents HoldRightEvents;

        public MasterEvents MiddleClickEvents;
        public MasterEvents DoubleMiddleClickEvents;
        public MasterEvents HoldMiddleEvents;

        public MasterEvents HighlightedEvents;
        public MasterEvents SelectedEvents;
        public MasterEvents DisabledEvents;
        public MasterEvents NormalizedEvents;

        public MasterEvents HoverDisabledEvents;
        public MasterEvents ClickDisabledEvents;

        public static GameObject s_LastSelected;
        public static InputAction s_LeftClickAction;
        public static InputAction s_RightClickAction;
        public static InputAction s_MiddleClickAction;

        // singleton
        static public GUI_Extensions_Master Instance;
        private void Awake()
        {
            if (Instance == null)
                Instance = this;
        }

        void OnEnable()
        {
            s_LeftClickAction = InputSystem.actions.FindAction(leftClickInputAction);
            s_LeftClickAction?.Enable();

            s_RightClickAction = InputSystem.actions.FindAction(rightClickInputAction);
            s_RightClickAction?.Enable();

            s_MiddleClickAction = InputSystem.actions.FindAction(middleClickInputAction);
            s_MiddleClickAction?.Enable();
        }
        void OnDisable()
        {
            s_LeftClickAction?.Disable();
            s_RightClickAction?.Disable();
            s_MiddleClickAction?.Disable();
        }

        public void CallEvent(MouseButton mouseButton, ClickType clickType, MasterEventCategory eventCategory)
        {
            switch (mouseButton)
            {
                case MouseButton.Left:
                    switch (clickType)
                    {
                        case ClickType.SingleClick:
                            if (!Interactions.HasFlag(PointerInteraction.LeftClick)) break;
                            CallEvent(LeftClickEvents, eventCategory); break;
                        case ClickType.DoubleClick:
                            if (!Interactions.HasFlag(PointerInteraction.LeftClick_Double)) break;
                            CallEvent(DoubleLeftClickEvents, eventCategory); break;
                        case ClickType.HoldClick:
                            if (!Interactions.HasFlag(PointerInteraction.LeftClick_Hold)) break;
                            CallEvent(HoldLeftEvents, eventCategory); break;
                    }
                    break;
                case MouseButton.Right:
                    switch (clickType)
                    {
                        case ClickType.SingleClick:
                            if (!Interactions.HasFlag(PointerInteraction.RightClick)) break;
                            CallEvent(RightClickEvents, eventCategory); break;
                        case ClickType.DoubleClick:
                            if (!Interactions.HasFlag(PointerInteraction.RightClick_Double)) break;
                            CallEvent(DoubleRightClickEvents, eventCategory); break;
                        case ClickType.HoldClick:
                            if (!Interactions.HasFlag(PointerInteraction.RightClick_Hold)) break;
                            CallEvent(HoldRightEvents, eventCategory); break;
                    }
                    break;
                case MouseButton.Middle:
                    switch (clickType)
                    {
                        case ClickType.SingleClick:
                            if (!Interactions.HasFlag(PointerInteraction.MiddleClick)) break;
                            CallEvent(MiddleClickEvents, eventCategory); break;
                        case ClickType.DoubleClick:
                            if (!Interactions.HasFlag(PointerInteraction.MiddleClick_Double)) break;
                            CallEvent(DoubleMiddleClickEvents, eventCategory); break;
                        case ClickType.HoldClick:
                            if (!Interactions.HasFlag(PointerInteraction.MiddleClick_Hold)) break;
                            CallEvent(HoldMiddleEvents, eventCategory); break;
                    }
                    break;
            }            
        }

        void CallEvent(MasterEvents clickEvents, MasterEventCategory eventCategory)
        {
            clickEvents.EventInvoker(eventCategory);
        }

        public void CallHoverDisabledEvents(MasterEventCategory category)
        {
            if (!Interactions.HasFlag(PointerInteraction.HoverDisabled)) return;
            CallEvent(HoverDisabledEvents, category);
        }
        public void CallClickDisabledEvents(MasterEventCategory category)
        {
            if (!Interactions.HasFlag(PointerInteraction.ClickDisabled)) return;
            CallEvent(ClickDisabledEvents, category);
        }

        public void CallStateEvent(PossibleElementStates state, MasterEventCategory eventCategory)
        {
            switch (state)
            {
                case PossibleElementStates.Normal:
                    NormalizedEvents.EventInvoker(eventCategory, false); break;
                case PossibleElementStates.Highlighted:
                    HighlightedEvents.EventInvoker(eventCategory, false); break;
                case PossibleElementStates.Selected:
                    SelectedEvents.EventInvoker(eventCategory, false); break;
                case PossibleElementStates.Disabled:
                    DisabledEvents.EventInvoker(eventCategory, false); break;
            }
        }

        private void LateUpdate()
        {
            if (SelectedObjectSticks && EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(GUI_Extensions_Master.s_LastSelected);

            GUI_Extensions_Master.s_LastSelected = EventSystem.current.currentSelectedGameObject;
        }

        private void OnValidate()
        {
            // Editor only
            // Remove any second script added to a scene
            if (Application.isPlaying) return;

            var all = FindObjectsByType<GUI_Extensions_Master>(FindObjectsSortMode.None);

            if (all.Length > 1)
            {
                Debug.LogWarning(
                    $"Only one instance of {nameof(GUI_Extensions_Master)} is allowed per scene",
                    this
                );

                // Delay destruction
                EditorApplication.delayCall += () =>
                {
                    if (this != null)
                        DestroyImmediate(this);
                };
            }
        }
    }
}