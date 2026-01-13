using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(RadialMenu))]
public class RadialMenuEditor : Editor
{
    RadialMenu menu;

    void OnEnable()
    {
        menu = (RadialMenu)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Radial Menu Tools", EditorStyles.boldLabel);

        if (GUILayout.Button("+ Add Button"))
            AddButton();

        if (GUILayout.Button("- Remove Selected Button"))
            RemoveSelected();
    }

    void AddButton()
    {
        Undo.RegisterCompleteObjectUndo(menu.gameObject, "Add Radial Button");

        // Create button
        GameObject button = new GameObject(
            $"RadialButton_{menu.items.Count}",
            typeof(RectTransform),
            typeof(Image),
            typeof(RadialMenuItem),
            typeof(RadialMenuItemInput)
        );

        button.transform.SetParent(menu.transform, false);

        RectTransform rect = button.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(64, 64);

        // Button background image
        Image bg = button.GetComponent<Image>();
        bg.sprite = menu.buttonBackground;
        bg.color = menu.defaultColor;

        // Icon child
        GameObject icon = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        icon.transform.SetParent(button.transform, false);

        RectTransform iconRect = icon.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.anchoredPosition = Vector2.zero;
        iconRect.sizeDelta = menu.iconSize;

        RadialMenuItem item = button.GetComponent<RadialMenuItem>();
        item.EnsureReferences(); // Initialize references
        menu.items.Add(item);

        // Apply defaults immediately
        menu.ApplyDefaultsToItem(item);
        menu.UpdateLayout();

        EditorUtility.SetDirty(menu);
    }

    void RemoveSelected()
    {
        if (!Selection.activeGameObject)
            return;

        RadialMenuItem item = Selection.activeGameObject.GetComponent<RadialMenuItem>();

        if (!item || !menu.items.Contains(item))
            return;

        Undo.RegisterCompleteObjectUndo(menu.gameObject, "Remove Radial Button");
        menu.items.Remove(item);
        Undo.DestroyObjectImmediate(item.gameObject);

        menu.UpdateLayout();
        EditorUtility.SetDirty(menu);
    }
}
