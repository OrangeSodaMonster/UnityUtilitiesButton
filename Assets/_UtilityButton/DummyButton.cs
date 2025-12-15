using System.ComponentModel;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(DummyEventTrigger))]
public class DummyButton : Button
{
    // Used for Navigation Only
    // Hiding any fild will also hide the 'Visualize' button that allows the visualization of navigation
    // Therefore I choose not to hide any field, but lock their values instead

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();

        if (transition != Transition.None)
            Debug.LogWarning("Transitions can't be controled in this dummy, use one of the ButtonState components to do so");
        transition = Transition.None;

        UtilityButtonScript utilityButton = GetComponent<UtilityButtonScript>();
        if(interactable != utilityButton.Interactable)
            Debug.LogWarning($"Interact can't be changed in this dummy, change it in {nameof(UtilityButtonScript)}");
        interactable = utilityButton.Interactable;

        if (onClick.GetPersistentEventCount() > 0)
        {
            Debug.LogWarning($"Click events can't be set in this dummy, Set them in {nameof(UtilityButtonScript)}");
            UnityEventTools.RemovePersistentListener(onClick, 0);
        }
    }
#endif

    protected override void Awake()
    {
        base.Awake();
        transition = Transition.None;
    }
}