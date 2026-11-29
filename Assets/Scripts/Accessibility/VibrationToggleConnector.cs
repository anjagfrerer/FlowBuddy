using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Verbindet den Vibrations-Schalter in den Einstellungen mit dem FeedbackManager.
/// Standard ist aus, der Zustand bleibt nach einem Neustart erhalten.
/// </summary>
[RequireComponent(typeof(Toggle))]
public class VibrationToggleConnector : MonoBehaviour
{
    private Toggle uiToggle;

    private void Awake()
    {
        uiToggle = GetComponent<Toggle>();
    }

    private void Start()
    {
        // Erst Wert setzen, dann Listener: sonst würde das Laden selbst speichern
        uiToggle.isOn = FeedbackManager.IsVibrationEnabled;
        uiToggle.onValueChanged.AddListener(FeedbackManager.SetVibrationEnabled);
    }

    private void OnDestroy()
    {
        if (uiToggle != null) uiToggle.onValueChanged.RemoveListener(FeedbackManager.SetVibrationEnabled);
    }
}
