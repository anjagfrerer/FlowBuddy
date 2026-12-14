using UnityEngine;
using UnityEditor;


[CustomEditor(typeof(DataManager))]
public class EditorInventory: Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if(GUILayout.Button("Clear Inventory",GUILayout.Height(30)))
            {
                ((DataManager)target).EditorClearInventory();
            }
        }
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Enter Play Mode to Enable this button.",MessageType.Info);
        }
    }
}