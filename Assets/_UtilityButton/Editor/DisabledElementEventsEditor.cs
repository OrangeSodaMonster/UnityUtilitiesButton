#if UNITY_EDITOR
using UnityEditor;

namespace GUI_Extensions
{
    [CustomEditor(typeof(DisabledElementEvents))]
    public class DisabledElementEventsEditor : Editor
    {
        SerializedProperty CallEventsOnHover;

        private void OnEnable()
        {
            CallEventsOnHover = serializedObject.FindProperty("CallEventsOnHover");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SerializedProperty prop = serializedObject.GetIterator();
            bool enterChildren = true;

            while (prop.NextVisible(enterChildren))
            {
                enterChildren = false;

                // Skip Script Field
                if (prop.name == "m_Script")
                    continue;

                if (prop.name == "CallDisabledHoverOnMaster" && CallEventsOnHover != null && !CallEventsOnHover.boolValue)
                    continue;

                if (prop.name == "OnHoverOverDisabledButton" && CallEventsOnHover != null && !CallEventsOnHover.boolValue)
                    continue;

                EditorGUILayout.PropertyField(prop, true);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif