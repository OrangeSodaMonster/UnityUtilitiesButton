#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GUI_Extensions
{
    [CustomEditor(typeof(GUI_Extensions_Master))]
    public class GUI_Extensions_MasterEditor : Editor
    {
        SerializedProperty defaultDoubleClickInterval;
        SerializedProperty defaultHoldDuration;

        SerializedProperty SelectedObjectSticks;

        SerializedProperty leftClickInputAction;
        SerializedProperty rightClickInputAction;
        SerializedProperty middleClickInputAction;

        SerializedProperty Interactions;

        //SerializedProperty UniversalMasterEvents;

        SerializedProperty LeftClickEvents;
        SerializedProperty DoubleLeftClickEvents;
        SerializedProperty HoldLeftEvents;

        SerializedProperty RightClickEvents;
        SerializedProperty DoubleRightClickEvents;
        SerializedProperty HoldRightEvents;

        SerializedProperty MiddleClickEvents;
        SerializedProperty DoubleMiddleClickEvents;
        SerializedProperty HoldMiddleEvents;

        SerializedProperty HighlightedEvents;
        SerializedProperty SelectedEvents;
        SerializedProperty DisabledEvents;
        SerializedProperty NormalizedEvents;

        SerializedProperty HoverDisabledEvents;
        SerializedProperty ClickDisabledEvents;

        void OnEnable()
        {
            defaultDoubleClickInterval = serializedObject.FindProperty("defaultDoubleClickInterval");
            defaultHoldDuration = serializedObject.FindProperty("defaultHoldDuration");

            SelectedObjectSticks = serializedObject.FindProperty("SelectedObjectSticks");

            leftClickInputAction = serializedObject.FindProperty("leftClickInputAction");
            rightClickInputAction = serializedObject.FindProperty("rightClickInputAction");
            middleClickInputAction = serializedObject.FindProperty("middleClickInputAction");

            Interactions = serializedObject.FindProperty("Interactions");

            //UniversalMasterEvents = serializedObject.FindProperty("UniversalMasterEvents");

            LeftClickEvents = serializedObject.FindProperty("LeftClickEvents");
            DoubleLeftClickEvents = serializedObject.FindProperty("DoubleLeftClickEvents");
            HoldLeftEvents = serializedObject.FindProperty("HoldLeftEvents");

            RightClickEvents = serializedObject.FindProperty("RightClickEvents");
            DoubleRightClickEvents = serializedObject.FindProperty("DoubleRightClickEvents");
            HoldRightEvents = serializedObject.FindProperty("HoldRightEvents");

            MiddleClickEvents = serializedObject.FindProperty("MiddleClickEvents");
            DoubleMiddleClickEvents = serializedObject.FindProperty("DoubleMiddleClickEvents");
            HoldMiddleEvents = serializedObject.FindProperty("HoldMiddleEvents");

            HighlightedEvents = serializedObject.FindProperty("HighlightedEvents");
            SelectedEvents = serializedObject.FindProperty("SelectedEvents");
            DisabledEvents = serializedObject.FindProperty("DisabledEvents");
            NormalizedEvents = serializedObject.FindProperty("NormalizedEvents");

            HoverDisabledEvents = serializedObject.FindProperty("HoverDisabledEvents");
            ClickDisabledEvents = serializedObject.FindProperty("ClickDisabledEvents");

        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(defaultDoubleClickInterval);
            EditorGUILayout.PropertyField(defaultHoldDuration);
            GUILayout.Space(8);
            EditorGUILayout.PropertyField(SelectedObjectSticks);
            GUILayout.Space(8);
            EditorGUILayout.PropertyField(leftClickInputAction);
            EditorGUILayout.PropertyField(rightClickInputAction);
            EditorGUILayout.PropertyField(middleClickInputAction);
            GUILayout.Space(8);
            EditorGUILayout.PropertyField(Interactions);
            GUILayout.Space(8);
            //EditorGUILayout.PropertyField(UniversalMasterEvents);
            //GUILayout.Space(8);

            var flags = (PointerInteraction)Interactions.intValue;

            if ((flags & PointerInteraction.LeftClick) != 0)
            {
                EditorGUILayout.PropertyField(LeftClickEvents);
            }

            if ((flags & PointerInteraction.LeftClick_Double) != 0)
            {
                EditorGUILayout.PropertyField(DoubleLeftClickEvents);
            }

            if ((flags & PointerInteraction.LeftClick_Hold) != 0)
            {
                EditorGUILayout.PropertyField(HoldLeftEvents);
            }

            if ((flags & PointerInteraction.RightClick) != 0)
            {
                EditorGUILayout.PropertyField(RightClickEvents);
            }

            if ((flags & PointerInteraction.RightClick_Double) != 0)
            {
                EditorGUILayout.PropertyField(DoubleRightClickEvents);
            }

            if ((flags & PointerInteraction.RightClick_Hold) != 0)
            {
                EditorGUILayout.PropertyField(HoldRightEvents);
            }

            if ((flags & PointerInteraction.MiddleClick) != 0)
            {
                EditorGUILayout.PropertyField(MiddleClickEvents);
            }

            if ((flags & PointerInteraction.MiddleClick_Double) != 0)
            {
                EditorGUILayout.PropertyField(DoubleMiddleClickEvents);
            }

            if ((flags & PointerInteraction.MiddleClick_Hold) != 0)
            {
                EditorGUILayout.PropertyField(HoldMiddleEvents);
            }

            if ((flags & PointerInteraction.Hover) != 0)
            {
                EditorGUILayout.PropertyField(HighlightedEvents);
            }

            if ((flags & PointerInteraction.Select) != 0)
            {
                EditorGUILayout.PropertyField(SelectedEvents);
            }

            if ((flags & PointerInteraction.Disable) != 0)
            {
                EditorGUILayout.PropertyField(DisabledEvents);
            }

            if ((flags & PointerInteraction.Normalize) != 0)
            {
                EditorGUILayout.PropertyField(NormalizedEvents);
            }

            if ((flags & PointerInteraction.HoverDisabled) != 0)
            {
                EditorGUILayout.PropertyField(HoverDisabledEvents);
            }

            if ((flags & PointerInteraction.ClickDisabled) != 0)
            {
                EditorGUILayout.PropertyField(ClickDisabledEvents);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif