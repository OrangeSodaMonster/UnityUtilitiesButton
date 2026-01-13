#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace GUI_Extensions
{    
    [CustomEditor(typeof(GUI_Extensions_PointerState))]
    public class GUI_Extents_PointerStateEditor : Editor
    {        
        public override void OnInspectorGUI()
        {
            GUILayout.Space(5);
            EditorGUILayout.LabelField("Controls the state of selectable UI elements\nUsed for transitions");
            GUILayout.Space(6);
        }
    }    
}
#endif