using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ShapeGenerator))]
public class ShapeGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ShapeGenerator generator = (ShapeGenerator)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Generate Shape"))
        {
            generator.Generate();

            // Чтобы Unity сохранил изменения префаба
            EditorUtility.SetDirty(generator);
        }
    }
}