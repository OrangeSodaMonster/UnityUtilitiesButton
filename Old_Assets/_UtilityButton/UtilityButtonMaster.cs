using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[Flags]
public enum InteractionOrigin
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

    Everything =
    LeftClick | LeftClick_Hold | LeftClick_Double |
    RightClick | RightClick_Hold | RightClick_Double |
    MiddleClick | MiddleClick_Hold | MiddleClick_Double |
    Hover | Select
}


// Can be customized
[Serializable]
public enum EventCategory
{
    None = 0,
    Basic = 1,
    Special = 2,
    Superior = 3,
}

// Customized to fit EventCategoriy
[Serializable]
public class ClickEvents
{
    [Tooltip("Always called")] public UnityEvent UniversalClickEvents;
    [Space]
    [Tooltip("When calling with matching category")] public UnityEvent BasicClickEvents;
    [Tooltip("When calling with matching category")] public UnityEvent SpecialClickEvents;
    [Tooltip("When calling with matching category")] public UnityEvent SuperiorClickEvents;

    public void EventInvoker(EventCategory category)
    {
        UniversalClickEvents.Invoke();

        switch (category)
        {
            case EventCategory.Basic:
                BasicClickEvents.Invoke(); break;
            case EventCategory.Special:
                SpecialClickEvents.Invoke(); break;
            case EventCategory.Superior:
                SuperiorClickEvents.Invoke(); break;
            default:
                break;
        }
    }
}

public class UtilityButtonMaster : MonoBehaviour
{
    [SerializeField, Range (0.05f,1)] float defaultDoubleClickDuration = 0.2f;
    public float DefaultDoubleClickDuration { get => defaultDoubleClickDuration; }
    [SerializeField, Range(0.2f, 10)] float defaultHoldDuration = 0.8f;
    public float DefaultHoldDuration { get => defaultHoldDuration; }
    [Tooltip("If true, clicking in unselectable objects will not deselect the current selected object")]
        public bool SelectedObjectSticks = true;

    [Space]
    [SerializeField, Tooltip("Click types that can call Universal Events")]
    InteractionOrigin UniversalClickTypes = InteractionOrigin.Everything;
    [Tooltip("Events called by any click type that is eligible")]
    public UnityEvent UniversalEvents;

    [Space]
    public ClickEvents LeftClickEvents;
    public ClickEvents DoubleLeftClickEvents;
    public ClickEvents HoldLeftEvents;
    [Space]
    public ClickEvents RightClickEvents;
    public ClickEvents DoubleRightClickEvents;
    public ClickEvents HoldRightEvents;
    [Space]
    public ClickEvents MiddleClickEvents;
    public ClickEvents DoubleMiddleClickEvents;
    public ClickEvents HoldMiddleEvents;
    [Space]
    public ClickEvents HoverEvents;
    public ClickEvents SelectEvents;
    public ClickEvents SelectByMoveEvents;

    public static GameObject s_LastSelected;
    public static InputAction s_Submit;
    public static InputAction s_Cancel;

    //Make this object the only instance
    static public UtilityButtonMaster Instance;
    private void Awake()
    {
        if(Instance == null)
            Instance = this;
    }

    void OnEnable()
    {
        s_Submit = InputSystem.actions.FindAction("Submit");
        s_Submit.Enable();

        s_Cancel = InputSystem.actions.FindAction("Cancel");
        s_Cancel.Enable();
    }
    void OnDisable()
    {
        s_Submit.Disable();
        s_Cancel.Disable();
    }

    public void CallEvent(InteractionOrigin clickEvent, EventCategory eventCategory)
    {
        UniversalEvents.Invoke();

        switch (clickEvent)
        {
            case InteractionOrigin.LeftClick:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.LeftClick)) break;
                LeftClickEvents.EventInvoker(eventCategory); break;
            case InteractionOrigin.LeftClick_Double:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.LeftClick_Double)) break;
                DoubleLeftClickEvents.EventInvoker(eventCategory); break;
            case InteractionOrigin.LeftClick_Hold:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.LeftClick_Hold)) break;
                HoldLeftEvents.EventInvoker(eventCategory); break;

            case InteractionOrigin.RightClick:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.RightClick)) break;
                RightClickEvents.EventInvoker(eventCategory); break;
            case InteractionOrigin.RightClick_Double:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.RightClick_Double)) break;
                DoubleRightClickEvents.EventInvoker(eventCategory); break;
            case InteractionOrigin.RightClick_Hold:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.RightClick_Hold)) break;
                HoldRightEvents.EventInvoker(eventCategory); break;

            case InteractionOrigin.MiddleClick:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.MiddleClick)) break;
                MiddleClickEvents.EventInvoker(eventCategory); break;
            case InteractionOrigin.MiddleClick_Double:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.MiddleClick_Double)) break;
                DoubleMiddleClickEvents.EventInvoker(eventCategory); break;
            case InteractionOrigin.MiddleClick_Hold:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.MiddleClick_Hold)) break;
                HoldMiddleEvents.EventInvoker(eventCategory); break;

            case InteractionOrigin.Hover:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.Hover)) break;
                HoverEvents.EventInvoker(eventCategory); break;
            case InteractionOrigin.Select:
                if (!UniversalClickTypes.HasFlag(InteractionOrigin.Select)) break;
                SelectEvents.EventInvoker(eventCategory); break;

            default:
                break;

        }
    }

    private void Update()
    {
        if (s_Submit.WasPressedThisFrame())  // Verifica se a tecla Submit foi pressionada
        {
            Debug.Log("Submit!");
        }
        else if (s_Submit.WasReleasedThisFrame())  // Verifica se a tecla Submit foi liberada
        {
            Debug.Log("Submit liberado");
        }

        if (s_Cancel.WasPressedThisFrame())  // Verifica se a tecla Submit foi pressionada
        {
            Debug.Log("Cancel!");
        }
        else if (s_Cancel.WasReleasedThisFrame())  // Verifica se a tecla Submit foi liberada
        {
            Debug.Log("Cancel liberado");
        }
    }

    private void LateUpdate()
    {
        if (SelectedObjectSticks && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(UtilityButtonMaster.s_LastSelected);

        UtilityButtonMaster.s_LastSelected = EventSystem.current.currentSelectedGameObject;
    }

}
