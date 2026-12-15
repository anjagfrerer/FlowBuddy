using UnityEngine;
using UnityEditor;


[CustomEditor(typeof(CheckoutPanel))]
public class EditorShop: Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        
        if(GUILayout.Button("Add Coins",GUILayout.Height(30)))
        {
            ((CheckoutPanel)target).EditorAddCoins();
        } 
    }
}