#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GUI_Extensions
{
    [CustomPropertyDrawer(typeof(MouseClick))]
    public class MouseClickDrawer : PropertyDrawer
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

            // Indentation
            EditorGUI.indentLevel++;

            position.y += EditorGUIUtility.singleLineHeight + 2;
            position.height = EditorGUIUtility.singleLineHeight;

            SerializedProperty clickTypes =
                property.FindPropertyRelative("ClickTypes");

            float eventScaleFactor = 5.5f;

            // Fields 
            EditorGUI.PropertyField(position, property.FindPropertyRelative("ClickTypes"));
            position.y += EditorGUIUtility.singleLineHeight + 2;

            if ((clickTypes.intValue & (int)ClickTypes.HoldClick) == 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("OnButtonDown"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            if ((clickTypes.intValue & (int)ClickTypes.SingleClick) != 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("CallClickOnMaster"));
                position.y += EditorGUIUtility.singleLineHeight + 2;

                EditorGUI.PropertyField(position, property.FindPropertyRelative("OnClick"));
                position.y += EditorGUIUtility.singleLineHeight * eventScaleFactor + 2;
            }

            if ((clickTypes.intValue & (int)ClickTypes.DoubleClick) != 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("CallDoubleClickOnMaster"));
                position.y += EditorGUIUtility.singleLineHeight + 2;

                EditorGUI.PropertyField(position, property.FindPropertyRelative("CustomDoubleClickInterval"));
                position.y += EditorGUIUtility.singleLineHeight + 2;

                EditorGUI.PropertyField(position, property.FindPropertyRelative("OnDoubleClick"));
                position.y += EditorGUIUtility.singleLineHeight * eventScaleFactor + 2;
            }

            if ((clickTypes.intValue & (int)ClickTypes.HoldClick) != 0)
            {
                EditorGUI.PropertyField(position, property.FindPropertyRelative("CallHoldOnMaster"));
                position.y += EditorGUIUtility.singleLineHeight + 2;

                EditorGUI.PropertyField(position, property.FindPropertyRelative("CustomHoldDuration"));
                position.y += EditorGUIUtility.singleLineHeight + 2;

                EditorGUI.PropertyField(position, property.FindPropertyRelative("OnHoldClick"));
                position.y += EditorGUIUtility.singleLineHeight + 2;
            }

            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded)
                return EditorGUIUtility.singleLineHeight;

            SerializedProperty clickTypes =
                property.FindPropertyRelative("ClickTypes");

            bool hasSingleClick = (clickTypes.intValue & (int)ClickTypes.SingleClick) != 0;
            bool hasDoubleClick = (clickTypes.intValue & (int)ClickTypes.DoubleClick) != 0;
            bool hasHoldClick = (clickTypes.intValue & (int)ClickTypes.HoldClick) != 0;

            if (clickTypes == null)
                return EditorGUIUtility.singleLineHeight +
                   10 * (EditorGUIUtility.singleLineHeight + 2);

            int linhas = 1;
            if (hasSingleClick && hasDoubleClick && hasHoldClick)
                linhas = 21;
            else if (!hasSingleClick && hasDoubleClick && hasHoldClick)
                linhas = 15;
            else if (hasSingleClick && hasDoubleClick)
                linhas = 15;
            else if (hasSingleClick && hasHoldClick)
                linhas = 14;
            else if (hasDoubleClick)
                linhas = 9;
            else if (hasHoldClick)
                linhas = 8;
            else if (hasSingleClick)
                linhas = 8;

            return EditorGUIUtility.singleLineHeight +
                       linhas * (EditorGUIUtility.singleLineHeight + 2);
        }
    }
}
#endif
