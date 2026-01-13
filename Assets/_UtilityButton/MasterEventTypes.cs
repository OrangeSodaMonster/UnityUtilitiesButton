using System;
using UnityEngine;
using UnityEngine.Events;

namespace GUI_Extensions
{
    // Can be customized
    [Serializable]
    public enum MasterEventCategory
    {
        None = 0,
        Basic = 1,
        Special = 2,
    }

    // Customized to fit EventCategory
    [Serializable]
    public class MasterEvents
    {
        [Tooltip("Always called")] public UnityEvent UniversalClickEvents;
        [Tooltip("When calling with matching category")] public UnityEvent BasicClickEvents;
        [Tooltip("When calling with matching category")] public UnityEvent SpecialClickEvents;

        public void EventInvoker(MasterEventCategory category, bool isClick = true)
        {
            if (isClick)
                UniversalClickEvents.Invoke();

            switch (category)
            {
                case MasterEventCategory.Basic:
                    BasicClickEvents.Invoke(); break;
                case MasterEventCategory.Special:
                    SpecialClickEvents.Invoke(); break;
                default:
                    break;
            }
        }
    }
}