#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GUI_Extensions
{
    [CustomEditor(typeof(AnimationByUiState), true)]
    [CanEditMultipleObjects]
    public class AnimationByUiStateEditor : Editor
    {
        SerializedProperty supportedStates;

        private void OnEnable()
        {
            supportedStates = serializedObject.FindProperty("supportedStates");
        }

        public override void OnInspectorGUI()
        {
            // Draw inspector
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

                if ((flags & States.RightPressed) == 0 && (flags & States.MiddlePressed) == 0)
                    if (prop.name == "DifferentiateMouseButtons")
                        continue;

                EditorGUILayout.PropertyField(prop, true);
            }

            serializedObject.ApplyModifiedProperties();

            //buttons
            AnimationByUiState comp = (AnimationByUiState)target;

            // Show or hide button
            if (!comp.HideGenerateControllerButton || comp == null)
            {
                if (GUILayout.Button("⚠  Auto Generate Controller"))
                {
                    comp.CreateAnimationController();
                }
            }

            // Show or hide button
            if (!comp.HideSetAnimatorsButton || comp == null)
            {
                if (GUILayout.Button("⚠  Set Animators On Targets"))
                {
                    comp.AddAnimatorAndControllerToAllTargets();
                }
            }
        }
    }
}
#endif