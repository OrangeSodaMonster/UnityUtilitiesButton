#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace GUI_Extensions
{
    [CustomPropertyDrawer(typeof(StatesColors))]
    public class StatesColorsDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            // Foldout
            Rect foldoutRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight
            );

            property.isExpanded = EditorGUI.Foldout(
                foldoutRect,
                property.isExpanded,
                label,
                true
            );

            if (!property.isExpanded)
            {
                EditorGUI.EndProperty();
                return;
            }

            // Default Indentation
            EditorGUI.indentLevel++;

            position.y += EditorGUIUtility.singleLineHeight + 2;
            position.height = EditorGUIUtility.singleLineHeight;

            // Supported states in main class
            SerializedProperty supportedStates =
                property.serializedObject.FindProperty("supportedStates");

            var flags = (States)supportedStates.intValue;

            // Bool in main class
            SerializedProperty differentiateClick =
                property.serializedObject.FindProperty("DifferentiateMouseButtons");

            // Fields
            if ( (flags & States.Normal) != 0 )
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("Normal"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            if ((flags & States.Highlighted) != 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("Highlighted"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            if ((flags & States.Pressed) != 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("Pressed"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            if ((flags & States.RightPressed) != 0 && differentiateClick != null && differentiateClick.boolValue)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("RightPressed"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            if ((flags & States.MiddlePressed) != 0 && differentiateClick != null && differentiateClick.boolValue)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("MiddlePressed"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            if ((flags & States.Selected) != 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("Selected"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            if ((flags & States.Disabled) != 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("Disabled"));
            }            

            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            int linhas = 0;

            // Supported states
            SerializedProperty supportedStates =
                property.serializedObject.FindProperty("supportedStates");

            // Bool in main class
            SerializedProperty differentiateClick =
                property.serializedObject.FindProperty("DifferentiateMouseButtons");

            var flags = (States)supportedStates.intValue;

            // Fields
            if ((flags & States.Normal) != 0)
                linhas++;
            if ((flags & States.Highlighted) != 0)
                linhas++;
            if ((flags & States.Pressed) != 0)
                linhas++;
            if ((flags & States.RightPressed) != 0 && differentiateClick != null && differentiateClick.boolValue)
                linhas++;
            if ((flags & States.MiddlePressed) != 0 && differentiateClick != null && differentiateClick.boolValue)
                linhas++;
            if ((flags & States.Selected) != 0)
                linhas++;
            if ((flags & States.Disabled) != 0)
                linhas++;

            if (!property.isExpanded)
                return EditorGUIUtility.singleLineHeight;   

            return EditorGUIUtility.singleLineHeight +
                   linhas * (EditorGUIUtility.singleLineHeight + 2);
        }
    }
}
#endif