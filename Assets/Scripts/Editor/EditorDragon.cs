using UnityEngine;
using UnityEditor;


[CustomEditor(typeof(DragonRenderer))]
public class EditorDragon : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (GUILayout.Button("Test Applaud", GUILayout.Height(30)))
            {
                ((DragonRenderer)target).Applaud();
            }

            if (GUILayout.Button("Test Feeding", GUILayout.Height(30)))
            {
                ((DragonRenderer)target).Feed();
            }
        }
        if (!Application.isPlaying)
            EditorGUILayout.HelpBox("Enter Play Mode to use.", MessageType.Info);
    }
}