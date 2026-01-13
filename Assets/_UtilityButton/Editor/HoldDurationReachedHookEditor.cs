#if UNITY_EDITOR
using UnityEditor;

namespace GUI_Extensions
{
    [CustomEditor(typeof(HoldDurationReachedHook))]
    public class HoldDurationReachedHookEditor : Editor
    {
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

                EditorGUILayout.PropertyField(prop, true);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif