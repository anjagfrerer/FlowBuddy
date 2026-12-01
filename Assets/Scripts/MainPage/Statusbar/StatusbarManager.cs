using System;
using UnityEngine;

/// <summary>
/// The Dragon Script makes the dragon an instance, and therefore persists his gameobject through scenes
/// </summary>
public class StatusBarManager : MonoBehaviour
{
    public static Action<int> OnStatusValueAdd;
    private StatusBarUI statusBar;

    [Header("Span")]
    [SerializeField] int minimumSatisfaction = 0;
    [SerializeField] int maximumSatisfaction = 100;

    void Awake()
    {
        statusBar = GetComponent<StatusBarUI>();
    }

    void Start()
    {
        statusBar.UpdateStatusBar(DataManager.Instance.appData.StatusValue);
        DragonRenderer.OnChangeMood(CheckMood(DataManager.Instance.appData.StatusValue));

        statusBar.setSpan(minimumSatisfaction,maximumSatisfaction);
    }

    void OnEnable()
    {
        OnStatusValueAdd += AddStatusValue;
    }

    void OnDisable()
    {
        OnStatusValueAdd -= AddStatusValue;
    }

    void AddStatusValue(int value)
    {
        var newValue = DataManager.Instance.appData.StatusValue + value;
        if((newValue < maximumSatisfaction + 10) && (newValue > minimumSatisfaction))
            DataManager.Instance.appData.StatusValue = newValue;
        else
            DataManager.Instance.appData.StatusValue = Math.Clamp(newValue,minimumSatisfaction,maximumSatisfaction);

            DataManager.Instance.SaveData();
            statusBar.UpdateStatusBar(DataManager.Instance.appData.StatusValue);
            DragonRenderer.OnChangeMood(CheckMood(DataManager.Instance.appData.StatusValue));
        
        
    }

    [Header("Mood Levels")]
    [SerializeField] int maxHappy = 60;
    [SerializeField] int maxOkay = 20;

    Mood CheckMood(int value)
    {
        if(value > maxHappy) return Mood.Happy;
        if(value > maxOkay) return Mood.Okay;
        return Mood.Sad;

    }
}
