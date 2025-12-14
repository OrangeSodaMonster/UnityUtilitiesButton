using System;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//[Flags]
//public enum ClickEvents
//{
//    LeftClick = 1,
//    LeftClick_Hold = 2,
//    LeftClick_Double = 4,

//    RightClick = 8,
//    RightClick_Hold = 16,
//    RightClick_Double = 32,

//    MiddleClick = 64,
//    MiddleClick_Hold = 128,
//    MiddleClick_Double = 256,

//    Hover = 512,
//    Select = 1024,

//    Everything =
//    LeftClick | LeftClick_Hold | LeftClick_Double |
//    RightClick | RightClick_Hold | RightClick_Double |
//    MiddleClick | MiddleClick_Hold | MiddleClick_Double |
//    Hover | Select
//}

[RequireComponent(typeof(Button))]
public class UtilityButtonScriptOLD : MonoBehaviour
{
    [SerializeField] UtilityButtonSOScript SOScript;
    [SerializeField] ClickType clickEvents = ClickType.LeftClick | ClickType.RightClick;
    
    public bool playHoverSound = true;
    public bool playSelectSound = true;

    //Public Events
    //Left
    public UnityEvent OnLeftClick = new();
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")] public float customDoubleLeftClickDuration = 0;
    public UnityEvent OnDoubleLeftClick = new();
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")] public float customHoldLeftDuration = 0;
    public UnityEvent OnHoldLeft = new();
    [Space]
    //Right
    public UnityEvent OnRightClick = new();
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")] public float customDoubleRightClickDuration = 0;
    public UnityEvent OnDoubleRightClick = new();
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")] public float customHoldRightDuration = 0;
    public UnityEvent OnHoldRight = new();

    //References
    Button button;
    float holdDuration;
    float doubleClickDuration;
    static GameObject lastSelected;
       

    private void Start()
    {
        button = GetComponentInChildren<Button>();
        if(customHoldLeftDuration <= 0)
            holdDuration = SOScript.DefaultHoldDuration;
        if (customDoubleLeftClickDuration <= 0)
            doubleClickDuration = SOScript.DefaultDoubleClickDuration;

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

        //EventTrigger.Entry submitEvent = new() { eventID = EventTriggerType.Submit };
        //submitEvent.callback.AddListener((eventData) => CallClickEvent());
        //trigger.triggers.Add(submitEvent);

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
    }
    void PointerUp(BaseEventData baseData)
    {
        PointerEventData pointerData = baseData as PointerEventData;
        if (pointerData.button == PointerEventData.InputButton.Left)
            LeftClickUp();        
        else if (pointerData.button == PointerEventData.InputButton.Right)
            RightClickUp();
    }

    private void Update()
    {
        LeftClickDealer();
        RightClickDealer();
    }

    #region LeftClick

    // Left Click
    bool isHoldingLClick;
    float holdingTimeLClick;
    bool leftClicked;
    float timeSinceLastLClick;

    bool isLeftClickDown;
    bool isLeftClickUp;

    bool calledLeftClick;
    float callLeftClickTimer;
    void LeftClickDown()
    {
        isHoldingLClick = true;
        isLeftClickDown = true;
    }

    void LeftClickUp()
    {
        isHoldingLClick = false;
        isLeftClickUp = true;
    }    

    void LeftClickDealer()
    {      
        if (isLeftClickUp)
        {
            leftClicked = true;

            if (clickEvents.HasFlag(ClickType.LeftClick_Hold) && holdingTimeLClick >= SOScript.DefaultHoldDuration)
                OnHoldLeft.Invoke();
            else if (clickEvents.HasFlag(ClickType.LeftClick_Double) && calledLeftClick && timeSinceLastLClick <= SOScript.DefaultDoubleClickDuration)
            {
                leftClicked = false;
                timeSinceLastLClick = 0;
                calledLeftClick = false;
                callLeftClickTimer = 0;
                OnDoubleLeftClick.Invoke();
            }
            else if (clickEvents.HasFlag(ClickType.LeftClick))
                calledLeftClick = true;

            holdingTimeLClick = 0;
        }

        if (calledLeftClick)
        {            
            if (!clickEvents.HasFlag(ClickType.LeftClick_Double)) // IF NOT USING DOUBLE CLICK, CALL INSTANTLY
                InvokeLeftClickEvent();
            else
                callLeftClickTimer += Time.unscaledDeltaTime;

            if (callLeftClickTimer >= SOScript.DefaultDoubleClickDuration)
                InvokeLeftClickEvent();
        }

        void InvokeLeftClickEvent()
        {
            calledLeftClick = false;
            callLeftClickTimer = 0;
            OnLeftClick.Invoke();
        }

        if (leftClicked)
            timeSinceLastLClick += Time.unscaledDeltaTime;

        if (isHoldingLClick)
            holdingTimeLClick += Time.unscaledDeltaTime;

        if (timeSinceLastLClick > SOScript.DefaultDoubleClickDuration)
        {
            leftClicked = false;
            timeSinceLastLClick = 0;
        }

        isLeftClickUp = false;
        isLeftClickDown = false;
    }

    #endregion

    #region RightClick

    // Right Click
    bool isHoldingRClick;
    float holdingTimeRClick;
    bool RightClicked;
    float timeSinceLastRClick;

    bool isRightClickDown;
    bool isRightClickUp;

    bool calledRightClick;
    float callRightClickTimer;
    void RightClickDown()
    {
        isHoldingRClick = true;
        isRightClickDown = true;
    }

    void RightClickUp()
    {
        isHoldingRClick = false;
        isRightClickUp = true;
    }

    void RightClickDealer()
    {
        if (isRightClickUp)
        {
            RightClicked = true;

            if (clickEvents.HasFlag(ClickType.RightClick_Hold) && holdingTimeRClick >= SOScript.DefaultHoldDuration)
                OnHoldRight.Invoke();
            else if (clickEvents.HasFlag(ClickType.RightClick_Double) && calledRightClick && timeSinceLastRClick <= SOScript.DefaultDoubleClickDuration)
            {
                RightClicked = false;
                timeSinceLastRClick = 0;
                calledRightClick = false;
                callRightClickTimer = 0;
                OnDoubleRightClick.Invoke();
            }
            else if (clickEvents.HasFlag(ClickType.RightClick))
                calledRightClick = true;

            holdingTimeRClick = 0;
        }

        if (calledRightClick)
        {
            if (!clickEvents.HasFlag(ClickType.RightClick_Double)) // IF NOT USING DOUBLE CLICK, CALL INSTANTLY
                InvokeRightClickEvent();
            else
                callRightClickTimer += Time.unscaledDeltaTime;

            if (callRightClickTimer >= SOScript.DefaultDoubleClickDuration)
                InvokeRightClickEvent();
        }

        void InvokeRightClickEvent()
        {
            calledRightClick = false;
            callRightClickTimer = 0;
            OnRightClick.Invoke();
        }

        if (RightClicked)
            timeSinceLastRClick += Time.unscaledDeltaTime;

        if (isHoldingRClick)
            holdingTimeRClick += Time.unscaledDeltaTime;

        if (timeSinceLastRClick > SOScript.DefaultDoubleClickDuration)
        {
            RightClicked = false;
            timeSinceLastRClick = 0;
        }

        isRightClickUp = false;
        isRightClickDown = false;
    }

    #endregion

    /////////////////
    //public void CallClickEvent()
    //{
    //    OnClick.Invoke();
    //}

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
}
