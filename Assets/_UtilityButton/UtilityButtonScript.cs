using System;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

class ClickState
{
    public bool isHolding;
    public float holdingTime;

    public bool clicked;
    public float timeSinceLastClick;

    public bool isDown;
    public bool isUp;

    public bool calledClick;
    public float callClickTimer;
}

[Serializable]
public enum MouseButton
{
    Left = 0,
    Right = 1,
    Middle = 2,
}

[Serializable]
public class MouseClick
{
    [HideInInspector] public MouseButton Button;

    [Tooltip("If default click events in the Master Script should be called")]
    public EventCategory CallClickOnMaster = EventCategory.None;
    public UnityEvent OnClick = new();

    [Tooltip("If default click events in the Master Script should be called")]
    public EventCategory CallDoubleClickOnMaster = EventCategory.None;
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")]
    public float CustomDoubleClickDuration = 0;
    public UnityEvent OnDoubleClick = new();

    [Tooltip("If default click events in the Master Script should be called")]
    public EventCategory CallHoldOnMaster = EventCategory.None;
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")]
    public float CustomHoldDuration = 0;
    public UnityEvent OnHoldClick = new();
}

    [RequireComponent(typeof(Button))]
public class UtilityButtonScript : MonoBehaviour
{
    [SerializeField] UtilityButtonMaster masterScript;
    [SerializeField] ClickType clickEvents = ClickType.LeftClick | ClickType.RightClick;
    
    public bool playHoverSound = true;
    public bool playSelectSound = true;

    //Public Events
    public MouseClick MouseLeft = new();
    public MouseClick MouseRight = new();
    public MouseClick MouseMiddle = new();
    [Space]    

    //References
    ClickState leftClick = new();
    ClickState rightClick = new();
    ClickState middleClick = new();
    Button button;
    static GameObject lastSelected;
       

    private void Start()
    {
        button = GetComponentInChildren<Button>(); 
        MouseLeft.Button = MouseButton.Left;
        MouseRight.Button = MouseButton.Right;
        MouseMiddle.Button = MouseButton.Middle;

        EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>()??button.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry moveEvent = new() { eventID = EventTriggerType.Move };
        moveEvent.callback.AddListener((eventData) => SelectOnMove());
        trigger.triggers.Add(moveEvent);

        EventTrigger.Entry hoverEvent = new() { eventID = EventTriggerType.PointerEnter };
        hoverEvent.callback.AddListener((eventData) => OnHover());
        trigger.triggers.Add(hoverEvent);

        EventTrigger.Entry pointerDownEvent = new() { eventID = EventTriggerType.PointerDown };
        pointerDownEvent.callback.AddListener(PointerDown);
        trigger.triggers.Add(pointerDownEvent);

        EventTrigger.Entry pointerUpEvent = new() { eventID = EventTriggerType.PointerUp };
        pointerUpEvent.callback.AddListener(PointerUp);
        trigger.triggers.Add(pointerUpEvent);

        EventTrigger.Entry selectEvent = new() { eventID = EventTriggerType.Select };
        selectEvent.callback.AddListener((eventData) => OnSelect());
        trigger.triggers.Add(selectEvent);
    }
    
    // Pointer Click Dealer

    void PointerDown(BaseEventData baseData)
    {
        PointerEventData pointerData = baseData as PointerEventData;
        if (pointerData.button == PointerEventData.InputButton.Left)
            LeftClickDown();
        else if (pointerData.button == PointerEventData.InputButton.Right)
            RightClickDown();
        else if (pointerData.button == PointerEventData.InputButton.Middle)
            MiddleClickDown();
    }
    void PointerUp(BaseEventData baseData)
    {
        PointerEventData pointerData = baseData as PointerEventData;
        if (pointerData.button == PointerEventData.InputButton.Left)
            LeftClickUp();
        else if (pointerData.button == PointerEventData.InputButton.Right)
            RightClickUp();
        else if (pointerData.button == PointerEventData.InputButton.Middle)
            MiddleClickUp();
    }

    #region Input Handlers
    void LeftClickDown()
    {
        leftClick.isHolding = true;
        leftClick.isDown = true;
    }

    void LeftClickUp()
    {
        leftClick.isHolding = false;
        leftClick.isUp = true;
    }
    void RightClickDown()
    {
        rightClick.isHolding = true;
        rightClick.isDown = true;
    }

    void RightClickUp()
    {
        rightClick.isHolding = false;
        rightClick.isUp = true;
    }
    void MiddleClickDown()
    {
        middleClick.isHolding = true;
        middleClick.isDown = true;
    }

    void MiddleClickUp()
    {
        middleClick.isHolding = false;
        middleClick.isUp = true;
    }
    #endregion


    private void Update()
    {
        HandleClick(
        leftClick,
        ClickType.LeftClick,
        ClickType.LeftClick_Double,
        ClickType.LeftClick_Hold,
        MouseLeft
        );

        HandleClick(
        rightClick,
        ClickType.RightClick,
        ClickType.RightClick_Double,
        ClickType.RightClick_Hold,
        MouseRight
        );

        HandleClick(
        middleClick,
        ClickType.MiddleClick,
        ClickType.MiddleClick_Double,
        ClickType.MiddleClick_Hold,
        MouseMiddle
        );
    }

    void HandleClick(
    ClickState state,
    ClickType single,
    ClickType dbl,
    ClickType hold,
    MouseClick mouseClick
)
    {
        float doubleClickInterval = 0;
        float holdDuration = 0;

        if (mouseClick.CustomDoubleClickDuration <= 0)
            doubleClickInterval = masterScript.DefaultDoubleClickDuration;
        if (mouseClick.CustomHoldDuration <= 0)
            holdDuration = masterScript.DefaultHoldDuration;

        if (state.isUp)
        {
            state.clicked = true;

            if (clickEvents.HasFlag(hold) &&
                state.holdingTime >= holdDuration)
            {
                mouseClick.OnHoldClick.Invoke();
                CallHoldEventOnMaster();
            }
            else if (clickEvents.HasFlag(dbl) &&
                state.calledClick && state.timeSinceLastClick <= doubleClickInterval)
            {
                ResetClick(state);
                mouseClick.OnDoubleClick.Invoke();
                CallDoubleClickEventOnMaster();
            }
            else
            {
                state.calledClick = true;
            }

            state.holdingTime = 0;
        }

        if (state.calledClick)
        {
            if (!clickEvents.HasFlag(dbl))
                InvokeSingleClick(state, mouseClick.OnClick);
            else
                state.callClickTimer += Time.unscaledDeltaTime;

            if (state.callClickTimer >= doubleClickInterval)
                InvokeSingleClick(state, mouseClick.OnClick);
        }

        if (state.clicked)
            state.timeSinceLastClick += Time.unscaledDeltaTime;

        if (state.isHolding)
            state.holdingTime += Time.unscaledDeltaTime;

        if (state.timeSinceLastClick > doubleClickInterval)
        {
            state.clicked = false;
            state.timeSinceLastClick = 0;
        }

        state.isUp = false;
        state.isDown = false;

        void CallHoldEventOnMaster()
        {
            if (mouseClick.CallHoldOnMaster != EventCategory.None)
            {
                switch (mouseClick.Button)
                {
                    case MouseButton.Left:
                        masterScript.CallEvent(ClickType.LeftClick_Hold, mouseClick.CallHoldOnMaster);
                        break;
                    case MouseButton.Right:
                        masterScript.CallEvent(ClickType.RightClick_Hold, mouseClick.CallHoldOnMaster);
                        break;
                    case MouseButton.Middle:
                        masterScript.CallEvent(ClickType.MiddleClick_Hold, mouseClick.CallHoldOnMaster);
                        break;
                }

            }
        }

        void CallDoubleClickEventOnMaster()
        {
            if (mouseClick.CallDoubleClickOnMaster != EventCategory.None)
            {
                switch (mouseClick.Button)
                {
                    case MouseButton.Left:
                        masterScript.CallEvent(ClickType.LeftClick_Double, mouseClick.CallDoubleClickOnMaster);
                        break;
                    case MouseButton.Right:
                        masterScript.CallEvent(ClickType.RightClick_Double, mouseClick.CallDoubleClickOnMaster);
                        break;
                    case MouseButton.Middle:
                        masterScript.CallEvent(ClickType.MiddleClick_Double, mouseClick.CallDoubleClickOnMaster);
                        break;
                }

            }
        }

        void CallClickEventOnMaster()
        {
            if (mouseClick.CallClickOnMaster != EventCategory.None)
            {
                switch (mouseClick.Button)
                {
                    case MouseButton.Left:
                        masterScript.CallEvent(ClickType.LeftClick, mouseClick.CallClickOnMaster);
                        break;
                    case MouseButton.Right:
                        masterScript.CallEvent(ClickType.RightClick, mouseClick.CallClickOnMaster);
                        break;
                    case MouseButton.Middle:
                        masterScript.CallEvent(ClickType.MiddleClick, mouseClick.CallClickOnMaster);
                        break;
                }
            }
        }

        void InvokeSingleClick(ClickState state, UnityEvent OnSingle)
        {
            state.calledClick = false;
            state.callClickTimer = 0;
            if (clickEvents.HasFlag(single))
                OnSingle.Invoke();

            CallClickEventOnMaster();
        }

        void ResetClick(ClickState state)
        {
            state.clicked = false;
            state.timeSinceLastClick = 0;
            state.calledClick = false;
            state.callClickTimer = 0;
        }
    }

    void SelectOnMove()
    {
        lastSelected = EventSystem.current.currentSelectedGameObject;
    }
    void OnHover()
    {
        if (playHoverSound)
            PlayHoverSound();

        //onHoverEvents?.Invoke();
        void PlayHoverSound()
        {
            //
        }
    }

    void OnSelect()
    {
        if (!button.enabled) return;

        if (playSelectSound && button.gameObject != lastSelected)
            PlaySelectSound();

        //onSelectionEvents?.Invoke();
        void PlaySelectSound()
        {
            //
        }
    }

    private void OnValidate()
    {
        masterScript = FindFirstObjectByType<UtilityButtonMaster>();

        if(masterScript == null)
        {
            Debug.LogWarning("Utility Button: No master script in scene");
        }
    }
}
