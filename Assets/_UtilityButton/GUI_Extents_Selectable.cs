using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

namespace GUI_Extensions
{    
    public class GUI_Extensions_Selectable : Selectable
    {
        // Used for Navigation and Interactable state only
        // Hiding any field will also hide the 'Visualize' button that allows the visualization of navigation flow
        // Therefore I choose not to hide any field, but lock their values instead

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (transition != Transition.None)
            {
                Debug.LogWarning("Transitions can not be set (or hidden apparently) in this component, use one of the ElementState components instead");
                transition = Transition.None;
            }
        }
#endif

        protected override void Awake()
        {
            base.Awake();
            transition = Transition.None;
        }
    }
}

