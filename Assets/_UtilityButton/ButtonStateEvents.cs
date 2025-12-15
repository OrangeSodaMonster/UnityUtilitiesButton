using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(UtilityButtonScript))]
public class ButtonStateEvents : MonoBehaviour
{   
    [Tooltip("What type of events in the Master Script should be called")]
    public EventCategory CallHoverOnMaster = EventCategory.None;
    public UnityEvent OnHover = new();

    public UnityEvent OnPressed = new();

    [Tooltip("What type of events in the Master Script should be called")]
    public EventCategory CallSelectOnMaster = EventCategory.None;
    public UnityEvent OnSelect = new();

    [Tooltip("What type of events in the Master Script should be called")]
    public EventCategory CallDisabledOnMaster = EventCategory.None;
    public UnityEvent OnDisabled = new();

    [Tooltip("What type of events in the Master Script should be called")]
    public EventCategory CallReturnToNormalOnMaster = EventCategory.None;
    public UnityEvent OnReturnToNormal = new();


    //References
    UtilityButtonScript _utilityButton;
    UtilityButtonMaster _utilityMaster;

    private void Start()
    {
        _utilityButton = GetComponent<UtilityButtonScript>();
        _utilityMaster = _utilityButton.MasterScript;
    }
}


