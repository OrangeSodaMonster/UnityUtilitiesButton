#if UNITY_EDITOR
using UnityEditor;

namespace GUI_Extensions
{    
    [CustomEditor(typeof(ColorTintByUiState))]
    public class ColorTintByUiStateEditor : Editor
    {
        SerializedProperty supportedStates;

        private void OnEnable()
        {
            supportedStates = serializedObject.FindProperty("supportedStates");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SerializedProperty prop = serializedObject.GetIterator();
            bool enterChildren = true;
            var flags = (States)supportedStates.intValue;

            while (prop.NextVisible(enterChildren))
            {
                enterChildren = false;

                // Skip Script Field
                if (prop.name == "m_Script")
                    continue;

                if((flags & States.RightPressed) == 0 && (flags & States.MiddlePressed) == 0)
                    if (prop.name == "DifferentiateMouseButtons")
                        continue;

                EditorGUILayout.PropertyField(prop, true);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }    
}
#endif