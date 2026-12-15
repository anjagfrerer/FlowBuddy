using UnityEngine;
using UnityEngine.Events;

public class InfoButton : MonoBehaviour
{
    [SerializeField] GameObject InfoPanel;

    void Start()
    {
        if (!InfoPanel)
        {
            Debug.LogError($"{name}: Infopanel is not set!");
            return;
        }
        InfoPanel.SetActive(false);
    }
    public void OnInfoButtonPress()
    {
        InfoPanel.SetActive(true);
    }
}
