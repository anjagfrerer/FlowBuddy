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

            if (GUILayout.Button("Delete Appdata (stops Play Mode)", GUILayout.Height(30)))
            {
                ((DataManager)target).Editor_DeleteData();
                EditorApplication.isPlaying = false;
            }
        }
        if (!Application.isPlaying)
            EditorGUILayout.HelpBox("Enter Play Mode to use.", MessageType.Info);

    }
}