using UnityEngine;
using UnityEditor;


[CustomEditor(typeof(DragonRenderer))]
public class EditorDragon: Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(false))
        {
            if(GUILayout.Button("Test Applaud",GUILayout.Height(30)))
            {
                ((DragonRenderer)target).Applaud();
            }

            if(GUILayout.Button("Test Feeding",GUILayout.Height(30)))
            {
                ((DragonRenderer)target).Feed();
            }
        }
    }
}