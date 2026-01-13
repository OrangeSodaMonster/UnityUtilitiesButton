using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "UtilityButtonSO", menuName = "UtilityButtonSO")]
public class UtilityButtonSOScript : ScriptableObject
{
    public float DefaultHoldDuration = 1f;
    public float DefaultDoubleClickDuration = 0.5f;
}
