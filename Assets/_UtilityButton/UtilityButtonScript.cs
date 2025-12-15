using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ClickState
{
    public bool IsPointerDown;
    public float PointerDownHoldingTime;

    public bool WasClicked;
    public float TimeSinceWasClicked;

    public bool IsPointerDownThisFrame;
    public bool IsPointerUpThisFrame;

    public bool CalledClick;
    public float CalledClickTimer;
}

[Serializable]
public class ButtonStatesContainer
{
    public bool IsLeftPressed;
    public bool IsRightPressed;
    public bool IsMiddlePressed;
    public bool IsAnyPressed;

    public bool IsHover;

    public bool IsSelected;

    public bool IsDisabled;

    public bool IsNormal;

    public UnityEvent OnChangedState = new();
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

    [Tooltip("What type of events in the Master Script should be called")]
    public EventCategory CallClickOnMaster = EventCategory.None;
    public UnityEvent OnClick = new();

    [Tooltip("What type of events in the Master Script should be called")]
    public EventCategory CallDoubleClickOnMaster = EventCategory.None;
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")]
    public float CustomDoubleClickDuration = 0;
    public UnityEvent OnDoubleClick = new();

    [Tooltip("What type of events in the Master Script should be called")]
    public EventCategory CallHoldOnMaster = EventCategory.None;
    [Tooltip("If 0 or lower will use the default value set in the ScriptableObject")]
    public float CustomHoldDuration = 0;
    public UnityEvent OnHoldClick = new();
}

[RequireComponent(typeof(DummyButton))]
public class UtilityButtonScript : MonoBehaviour
{
    [SerializeField] UtilityButtonMaster masterScript;
    public UtilityButtonMaster MasterScript { get => masterScript; }
    public bool Interactable = true;
    [SerializeField] InteractionOrigin pointerEvents = InteractionOrigin.LeftClick | InteractionOrigin.RightClick;
    [Space]
    
    //Public Events
    [SerializeField, Tooltip("If true, the first click will only select the object without calling any event")]
    bool firstLeftClickSelects = false;
    public MouseClick MouseLeft = new();
    public bool RightClickSelects = false;
    [SerializeField, Tooltip("If true, the first click will only select the object without calling any event")]
    bool firstRightClickSelects = false;
    public MouseClick MouseRight = new();
    public bool MiddleClickSelects = false;
    [SerializeField, Tooltip("If true, the first click will only select the object without calling any event")]
    bool firstMiddleClickSelects = false;
    public MouseClick MouseMiddle = new();
    [Space]
    [HideInInspector] public ButtonStatesContainer ButtonStates = new(); 

    //References and Variables
    public ClickState LeftClick = new();
    public ClickState RightClick = new();
    public ClickState MiddleClick = new();
    [NonSerialized] DummyButton _button;
    [NonSerialized] bool _justSelected = false;
    [NonSerialized] ButtonStatesContainer _previousButtonStates = new();
    
    // To visualize states in the Debug window of the inspector
    bool _isHover;
    bool _isPressed;
    bool _isSelected;
    bool _isDisabled;
    bool _isNormal;

    private void Start()
    {
        _button = GetComponent<DummyButton>();
        
        MouseLeft.Button = MouseButton.Left;
        MouseRight.Button = MouseButton.Right;
        MouseMiddle.Button = MouseButton.Middle;

        DummyEventTrigger trigger = _button.gameObject.GetComponent<DummyEventTrigger>()??_button.gameObject.AddComponent<DummyEventTrigger>();

        EventTrigger.Entry hoverEnterEvent = new() { eventID = EventTriggerType.PointerEnter };
        hoverEnterEvent.callback.AddListener((eventData) => OnHoverEnter());
        trigger.triggers.Add(hoverEnterEvent);

        EventTrigger.Entry hoverExitEvent = new() { eventID = EventTriggerType.PointerExit };
        hoverExitEvent.callback.AddListener((eventData) => OnHoverExit());
        trigger.triggers.Add(hoverExitEvent);

        EventTrigger.Entry pointerDownEvent = new() { eventID = EventTriggerType.PointerDown };
        pointerDownEvent.callback.AddListener(PointerDown);
        trigger.triggers.Add(pointerDownEvent);

        EventTrigger.Entry pointerUpEvent = new() { eventID = EventTriggerType.PointerUp };
        pointerUpEvent.callback.AddListener(PointerUp);
        trigger.triggers.Add(pointerUpEvent);

        //EventTrigger.Entry selectEvent = new() { eventID = EventTriggerType.Select };
        //selectEvent.callback.AddListener((eventData) => OnSelected());
        //trigger.triggers.Add(selectEvent);

        //EventTrigger.Entry deselectEvent = new() { eventID = EventTriggerType.Deselect };
        //deselectEvent.callback.AddListener((eventData) => OnDeselected());
        //trigger.triggers.Add(deselectEvent);
    }   

    void PointerDown(BaseEventData baseData)
    {
        PointerEventData pointerData = baseData as PointerEventData;
        if (pointerData.button == PointerEventData.InputButton.Left)
            LeftClickDown();
        else if (pointerData.button == PointerEventData.InputButton.Right)
        {
            RightClickDown();
            if(RightClickSelects)
                EventSystem.current.SetSelectedGameObject(_button.gameObject);
        }
        else if (pointerData.button == PointerEventData.InputButton.Middle)
        {
            MiddleClickDown();
            if (MiddleClickSelects)
                EventSystem.current.SetSelectedGameObject(_button.gameObject);
        }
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
        LeftClick.IsPointerDown = true;
        LeftClick.IsPointerDownThisFrame = true;
    }
    void LeftClickUp()
    {
        LeftClick.IsPointerDown = false;
        LeftClick.IsPointerUpThisFrame = true;
    }
    void RightClickDown()
    {
        RightClick.IsPointerDown = true;
        RightClick.IsPointerDownThisFrame = true;
    }

    void RightClickUp()
    {
        RightClick.IsPointerDown = false;
        RightClick.IsPointerUpThisFrame = true;
    }
    void MiddleClickDown()
    {
        MiddleClick.IsPointerDown = true;
        MiddleClick.IsPointerDownThisFrame = true;
    }

    void MiddleClickUp()
    {
        MiddleClick.IsPointerDown = false;
        MiddleClick.IsPointerUpThisFrame = true;
    }
    #endregion


    private void Update()
    {
        HandleClick(
        LeftClick,
        InteractionOrigin.LeftClick,
        InteractionOrigin.LeftClick_Double,
        InteractionOrigin.LeftClick_Hold,
        MouseLeft
        );

        HandleClick(
        RightClick,
        InteractionOrigin.RightClick,
        InteractionOrigin.RightClick_Double,
        InteractionOrigin.RightClick_Hold,
        MouseRight
        );

        HandleClick(
        MiddleClick,
        InteractionOrigin.MiddleClick,
        InteractionOrigin.MiddleClick_Double,
        InteractionOrigin.MiddleClick_Hold,
        MouseMiddle
        );

        StatesHandler();
        CheckButtonStateChanges();
        ButtonStatesDebugView();
    }

    void HandleClick(
    ClickState state,
    InteractionOrigin single,
    InteractionOrigin dbl,
    InteractionOrigin hold,
    MouseClick mouseClick
)
    {
        float doubleClickInterval = 0;
        float holdDuration = 0;        

        if (mouseClick.CustomDoubleClickDuration <= 0)
            doubleClickInterval = masterScript.DefaultDoubleClickDuration;
        if (mouseClick.CustomHoldDuration <= 0)
            holdDuration = masterScript.DefaultHoldDuration;

        if ((mouseClick.Button == MouseButton.Left || mouseClick.Button == MouseButton.Right && firstRightClickSelects ||
            mouseClick.Button == MouseButton.Middle && firstMiddleClickSelects) &&
            state.IsPointerDownThisFrame && firstLeftClickSelects && UtilityButtonMaster.s_LastSelected != _button.gameObject)
        {
            _justSelected = true;
        }

        if (state.IsPointerUpThisFrame && !_justSelected)
        {
            state.WasClicked = true;

            if (pointerEvents.HasFlag(hold) &&
                state.PointerDownHoldingTime >= holdDuration)
            {
                mouseClick.OnHoldClick.Invoke();
                CallHoldEventOnMaster();
            }
            else if (pointerEvents.HasFlag(dbl) &&
                state.CalledClick && state.TimeSinceWasClicked <= doubleClickInterval)
            {
                ResetClick(state);
                mouseClick.OnDoubleClick.Invoke();
                CallDoubleClickEventOnMaster();
            }
            else
            {
                state.CalledClick = true;
            }

            state.PointerDownHoldingTime = 0;            
        }
        else if (state.IsPointerUpThisFrame)
        {
            _justSelected = false;
        }

        if (state.CalledClick)
        {
            if (!pointerEvents.HasFlag(dbl))
                InvokeSingleClick(state, mouseClick.OnClick);
            else
                state.CalledClickTimer += Time.unscaledDeltaTime;

            if (state.CalledClickTimer >= doubleClickInterval)
                InvokeSingleClick(state, mouseClick.OnClick);
        }

        if (state.WasClicked)
            state.TimeSinceWasClicked += Time.unscaledDeltaTime;

        if (state.IsPointerDown)
            state.PointerDownHoldingTime += Time.unscaledDeltaTime;

        if (state.TimeSinceWasClicked > doubleClickInterval)
        {
            state.WasClicked = false;
            state.TimeSinceWasClicked = 0;
        }

        state.IsPointerUpThisFrame = false;
        state.IsPointerDownThisFrame = false;

        void CallHoldEventOnMaster()
        {
            if (mouseClick.CallHoldOnMaster != EventCategory.None)
            {
                switch (mouseClick.Button)
                {
                    case MouseButton.Left:
                        masterScript.CallEvent(InteractionOrigin.LeftClick_Hold, mouseClick.CallHoldOnMaster);
                        break;
                    case MouseButton.Right:
                        masterScript.CallEvent(InteractionOrigin.RightClick_Hold, mouseClick.CallHoldOnMaster);
                        break;
                    case MouseButton.Middle:
                        masterScript.CallEvent(InteractionOrigin.MiddleClick_Hold, mouseClick.CallHoldOnMaster);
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
                        masterScript.CallEvent(InteractionOrigin.LeftClick_Double, mouseClick.CallDoubleClickOnMaster);
                        break;
                    case MouseButton.Right:
                        masterScript.CallEvent(InteractionOrigin.RightClick_Double, mouseClick.CallDoubleClickOnMaster);
                        break;
                    case MouseButton.Middle:
                        masterScript.CallEvent(InteractionOrigin.MiddleClick_Double, mouseClick.CallDoubleClickOnMaster);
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
                        masterScript.CallEvent(InteractionOrigin.LeftClick, mouseClick.CallClickOnMaster);
                        break;
                    case MouseButton.Right:
                        masterScript.CallEvent(InteractionOrigin.RightClick, mouseClick.CallClickOnMaster);
                        break;
                    case MouseButton.Middle:
                        masterScript.CallEvent(InteractionOrigin.MiddleClick, mouseClick.CallClickOnMaster);
                        break;
                }
            }
        }

        void InvokeSingleClick(ClickState state, UnityEvent OnSingle)
        {
            state.CalledClick = false;
            state.CalledClickTimer = 0;
            if (pointerEvents.HasFlag(single))
                OnSingle.Invoke();

            CallClickEventOnMaster();
        }

        void ResetClick(ClickState state)
        {
            state.WasClicked = false;
            state.TimeSinceWasClicked = 0;
            state.CalledClick = false;
            state.CalledClickTimer = 0;
        }
    }

    void OnHoverEnter()
    {
       ButtonStates.IsHover = true;
    }

    void OnHoverExit()
    {
        ButtonStates.IsHover = false;
    }

    void StatesHandler()
    {
        if (EventSystem.current.currentSelectedGameObject == _button.gameObject)
            ButtonStates.IsSelected = true;
        else
            ButtonStates.IsSelected = false;

        if (ButtonStates.IsHover && LeftClick.IsPointerDown)
            ButtonStates.IsLeftPressed = true;
        else
            ButtonStates.IsLeftPressed = false;

        if (ButtonStates.IsHover && RightClick.IsPointerDown)
            ButtonStates.IsRightPressed = true;
        else
            ButtonStates.IsRightPressed = false;

        if (ButtonStates.IsHover && MiddleClick.IsPointerDown)
            ButtonStates.IsMiddlePressed = true;
        else
            ButtonStates.IsMiddlePressed = false;

        if(ButtonStates.IsLeftPressed || ButtonStates.IsRightPressed && RightClickSelects || ButtonStates.IsMiddlePressed && MiddleClickSelects)
            ButtonStates.IsAnyPressed = true;
        else
            ButtonStates.IsAnyPressed = false;

        ButtonStates.IsDisabled = !Interactable;

        if(!ButtonStates.IsAnyPressed && !ButtonStates.IsHover && !ButtonStates.IsSelected && !ButtonStates.IsDisabled)
            ButtonStates.IsNormal = true;
        else
            ButtonStates.IsNormal = false;
    }

    void CheckButtonStateChanges()
    {
        bool hasChanged = false;

        if (ButtonStates.IsHover != _previousButtonStates.IsHover)
            hasChanged = true;

        if (ButtonStates.IsAnyPressed != _previousButtonStates.IsAnyPressed)
            hasChanged = true;

        if (ButtonStates.IsSelected != _previousButtonStates.IsSelected)
            hasChanged = true;

        if (ButtonStates.IsDisabled != _previousButtonStates.IsDisabled)
            hasChanged = true;

        if (hasChanged)
        {
            ButtonStates.OnChangedState.Invoke();
        }

        SetPreviousStates();

        void SetPreviousStates()
        {
            _previousButtonStates.IsLeftPressed = ButtonStates.IsLeftPressed;
            _previousButtonStates.IsRightPressed = ButtonStates.IsRightPressed;
            _previousButtonStates.IsMiddlePressed = ButtonStates.IsMiddlePressed;
            _previousButtonStates.IsAnyPressed = ButtonStates.IsAnyPressed;
            _previousButtonStates.IsHover = ButtonStates.IsHover;
            _previousButtonStates.IsSelected = ButtonStates.IsSelected;
            _previousButtonStates.IsDisabled = ButtonStates.IsDisabled;
            _previousButtonStates.IsNormal = ButtonStates.IsNormal; 
        }
    }
    void ButtonStatesDebugView()
    {
        _isHover = ButtonStates.IsHover;
        _isPressed = ButtonStates.IsAnyPressed;
        _isSelected = ButtonStates.IsSelected;
        _isDisabled = ButtonStates.IsDisabled;
        _isNormal = ButtonStates.IsNormal;
    }

    private void OnValidate()
    {
        masterScript = FindFirstObjectByType<UtilityButtonMaster>();

        if(masterScript == null)
        {
            Debug.LogWarning("Utility Button: No master script in scene");
        }

        if(!RightClickSelects)
            firstRightClickSelects = false;

        if (!MiddleClickSelects)
            firstMiddleClickSelects = false;
      
        SyncButtonInteractable();
    }

    void SyncButtonInteractable()
    {
        if(_button == null) _button = GetComponent<DummyButton>();
        _button.interactable = Interactable;
    }
}
