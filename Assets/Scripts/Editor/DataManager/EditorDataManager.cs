using UnityEngine;
using UnityEditor;


[CustomEditor(typeof(DataManager))]
public class EditorDataManager : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();

        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (GUILayout.Button("Clear Inventory", GUILayout.Height(30)))
            {
                ((DataManager)target).EditorClearInventory();
            }

            if (GUILayout.Button("ResetEnergy", GUILayout.Height(30)))
            {
                ((DataManager)target).appData.user.energySpentToday = 0;
                ((DataManager)target).SaveData();
            }

            if (GUILayout.Button("Reduce Status", GUILayout.Height(30)))
            {
                StatusBarManager.OnStatusValueAdd(-15);
            }

            if (GUILayout.Button("Reset Username", GUILayout.Height(30)))
            {
                ((DataManager)target).appData.user.username = null;
                ((DataManager)target).SaveData();
            }
        }
        if (!Application.isPlaying)
            EditorGUILayout.HelpBox("Enter Play Mode to use.", MessageType.Info);

    }
}