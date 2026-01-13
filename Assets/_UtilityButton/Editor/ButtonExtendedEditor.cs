#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GUI_Extensions
{
    [CustomEditor(typeof(ButtonExtended))]
    public class ButtonExtendedEditor : Editor
    {
        SerializedProperty clickOrigins;
        SerializedProperty firstClickSelects;
        SerializedProperty MouseLeft;
        SerializedProperty RightClickSelects;
        SerializedProperty firstRightClickSelects;
        SerializedProperty MouseRight;
        SerializedProperty MiddleClickSelects;
        SerializedProperty firstMiddleClickSelects;
        SerializedProperty MouseMiddle;


        void OnEnable()
        {
            clickOrigins = serializedObject.FindProperty("clickOrigins");

            firstClickSelects = serializedObject.FindProperty("FirstClickSelects");
            MouseLeft = serializedObject.FindProperty("LeftMouseButton");

            RightClickSelects = serializedObject.FindProperty("RightClickSelects");
            firstRightClickSelects = serializedObject.FindProperty("FirstRightClickSelects");
            MouseRight = serializedObject.FindProperty("RightMouseButton");

            MiddleClickSelects = serializedObject.FindProperty("MiddleClickSelects");
            firstMiddleClickSelects = serializedObject.FindProperty("FirstMiddleClickSelects");
            MouseMiddle = serializedObject.FindProperty("MiddleMouseButton");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(clickOrigins);

            var flags = (MouseButtons)clickOrigins.intValue;

            if ((flags & MouseButtons.Left) != 0)
            {
                GUILayout.Space(8);
                EditorGUILayout.LabelField("      Left Mouse Button", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(firstClickSelects);
                EditorGUILayout.PropertyField(MouseLeft);
            }

            if ((flags & MouseButtons.Right) != 0)
            {
                GUILayout.Space(8);
                EditorGUILayout.LabelField("      Right Mouse Button", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(RightClickSelects);
                EditorGUILayout.PropertyField(firstRightClickSelects);
                EditorGUILayout.PropertyField(MouseRight);
            }

            if ((flags & MouseButtons.Middle) != 0)
            {
                GUILayout.Space(8);
                EditorGUILayout.LabelField("      Middle Mouse Button", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(MiddleClickSelects);
                EditorGUILayout.PropertyField(firstMiddleClickSelects);
                EditorGUILayout.PropertyField(MouseMiddle);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif