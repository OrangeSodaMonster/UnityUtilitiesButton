#if UNITY_EDITOR
using GUI_Extensions;
using System.ComponentModel;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class AddGUI_ExtensionsToMenu
{
    [MenuItem("GameObject/UI/OSM Utility Button", false)]
    static void CreateOSM_ButtonMenu()
    {
        GameObject buttonGO = new GameObject("Button (OSM)");        

        // Se quiser adicionar componentes
        ButtonExtended button = buttonGO.AddComponent<ButtonExtended>();       

        Image image = buttonGO.AddComponent<Image>();
        string spriteGuid = "420902cfccd827d42a8b1465ee37edae";
        string spritePath = AssetDatabase.GUIDToAssetPath(spriteGuid);
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if(image != null)
        {
            image.rectTransform.sizeDelta = new Vector2(160, 30);
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
        }        

        GameObject textGO = new GameObject("Text (TMP)");
        textGO.transform.SetParent(buttonGO.transform);
        TextMeshProUGUI text = textGO.AddComponent<TextMeshProUGUI>();
        if(text != null)
        {
            text.fontSize = 24;
            text.text = "Button";
            text.alignment = TextAlignmentOptions.Center;
            text.color = new(0.2f, 0.2f, 0.2f);
        }

        ColorTintByUiState stateColor = buttonGO.AddComponent<ColorTintByUiState>();        

        //Move Image Up
        CanvasRenderer canvasRenderer = buttonGO.GetComponent<CanvasRenderer>();
        if(canvasRenderer != null)
        {
            UnityEditorInternal.ComponentUtility.MoveComponentUp(canvasRenderer);
            UnityEditorInternal.ComponentUtility.MoveComponentUp(canvasRenderer);
        }
        if (image != null)
        {
            UnityEditorInternal.ComponentUtility.MoveComponentUp(image);
            UnityEditorInternal.ComponentUtility.MoveComponentUp(image);
        }

        // Coloca como filho do objeto selecionado (se houver)
        if (Selection.activeTransform != null)
        {
            buttonGO.transform.SetParent(Selection.activeTransform);

            if(buttonGO.GetComponentInParent<Canvas>() == null)
            {
                GameObject canvasGO = new GameObject("Canvas");
                Canvas canvas = canvasGO.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGO.AddComponent<CanvasScaler>();
                canvasGO.AddComponent<GraphicRaycaster>();

                canvasGO.transform.SetParent(buttonGO.transform.parent);
                buttonGO.transform.SetParent(canvasGO.transform);                
            }
        }

        RectTransform rect = buttonGO.GetComponent<RectTransform>();
        // Centraliza corretamente
        if(rect != null)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot     = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
        }

        // limpa a seleção
        Selection.activeObject = null;

        // Re-Seleciona o objeto recém-criado
        EditorApplication.delayCall += () =>
        {
            if (buttonGO != null)
                Selection.activeGameObject = buttonGO;
        };       

        // Registra Undo (importante!)
        Undo.RegisterCreatedObjectUndo(buttonGO, "Create My Custom Object");
    }

    [MenuItem("GameObject/UI/OSM Utility Master", true)]
    static bool CreateOSM_ButtonMaster()
    {        
        // Procura na cena inteira (inclusive inativos)
        GUI_Extensions_Master master =
            UnityEngine.Object.FindAnyObjectByType<GUI_Extensions_Master>(
                FindObjectsInactive.Include
            );

        // O menu só aparece habilitado se NÃO existir um
        return master == null;
    }

    [MenuItem("GameObject/UI/OSM Utility Master", false)]
    static void CreateOSM_ButtonMaster(MenuCommand menuCommand)
    {
        GameObject buttonGO = new GameObject("Button (OSM)");

        // Se quiser adicionar componentes
        buttonGO.AddComponent<GUI_Extensions_Master>();

        // Coloca como filho do objeto selecionado (se houver)
        if (Selection.activeTransform != null)
        {
            buttonGO.transform.SetParent(Selection.activeTransform);
        }

        // Seleciona o objeto recém-criado
        Selection.activeGameObject = buttonGO;

        // Registra Undo (importante!)
        Undo.RegisterCreatedObjectUndo(buttonGO, "Create My Custom Object");
    }
}
#endif
