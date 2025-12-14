using System;
using UnityEngine;
using UnityEngine.Events;

[Flags]
public enum ClickType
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

    EnterHover = 512,
    ExitHover = 4096,
    Select = 1024,
    Deselect = 2048,

    Everything =
    LeftClick | LeftClick_Hold | LeftClick_Double |
    RightClick | RightClick_Hold | RightClick_Double |
    MiddleClick | MiddleClick_Hold | MiddleClick_Double |
    EnterHover | ExitHover | Select | Deselect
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

    [Space]
    [SerializeField, Tooltip("Click types that can call Universal Events")]
    ClickType UniversalClickTypes = ClickType.LeftClick|ClickType.RightClick;
    [Tooltip("Events called by any click type that is eligible")]
    public UnityEvent UniversalEvents;

    [Space]
    [SerializeField] ClickEvents LeftClickEvents;
    [SerializeField] ClickEvents DoubleLeftClickEvents;
    [SerializeField] ClickEvents HoldLeftEvents;
    [Space]
    [SerializeField] ClickEvents RightClickEvents;
    [SerializeField] ClickEvents DoubleRightClickEvents;
    [SerializeField] ClickEvents HoldRightEvents;
    [Space]
    [SerializeField] ClickEvents MiddleClickEvents;
    [SerializeField] ClickEvents DoubleMiddleClickEvents;
    [SerializeField] ClickEvents HoldMiddleEvents;

    //Make this object the only instance
    static public UtilityButtonMaster Instance;
    private void Awake()
    {
        if(Instance == null)
            Instance = this;
    }


    public void CallEvent(ClickType clickEvent, EventCategory eventCategory)
    {
        UniversalEvents.Invoke();

        switch (clickEvent)
        {
            case ClickType.LeftClick:
                LeftClickEvents.EventInvoker(eventCategory); break;
            case ClickType.LeftClick_Double:
                DoubleLeftClickEvents.EventInvoker(eventCategory); break;
            case ClickType.LeftClick_Hold:
                HoldLeftEvents.EventInvoker(eventCategory); break;

            case ClickType.RightClick:
                RightClickEvents.EventInvoker(eventCategory); break;
            case ClickType.RightClick_Double:
                DoubleRightClickEvents.EventInvoker(eventCategory); break;
            case ClickType.RightClick_Hold:
                HoldRightEvents.EventInvoker(eventCategory); break;

            case ClickType.MiddleClick:
                MiddleClickEvents.EventInvoker(eventCategory); break;
            case ClickType.MiddleClick_Double:
                DoubleMiddleClickEvents.EventInvoker(eventCategory); break;
            case ClickType.MiddleClick_Hold:
                HoldMiddleEvents.EventInvoker(eventCategory); break;

            default:
                break;

        }
    }

}
