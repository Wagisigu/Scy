using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(NavigationGridManager))]
public class NavigationGridManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();

        if (GUILayout.Button("Generate Grid"))
        {
            ((NavigationGridManager)target).GenerateGrid();
        }
    }
}
