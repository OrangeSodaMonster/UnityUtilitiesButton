using GUI_Extensions;
using UnityEngine;
using UnityEngine.Events;

public class HoldDurationReachedHook : MonoBehaviour
{
    public MouseButtons MouseButtons = MouseButtons.Left;
    public ButtonExtended HoldOrigin;
    [Space]
    public UnityEvent OnHoldDurationReached = new();

    private void Start()
    {
        if (MouseButtons.HasFlag(MouseButtons.Left))
            HoldOrigin.OnLeftHoldDurationReached.AddListener(CallEvent);

        if (MouseButtons.HasFlag(MouseButtons.Right))
            HoldOrigin.OnRightHoldDurationReached.AddListener(CallEvent);

        if (MouseButtons.HasFlag(MouseButtons.Middle))
            HoldOrigin.OnMiddleHoldDurationReached.AddListener(CallEvent);
    }

    void CallEvent()
    {
        OnHoldDurationReached.Invoke();
    }


}
