using UnityEngine;

public enum FeedbackType
{
    Success,
    Error
}

/// <summary>
/// Zentrale Stelle für haptisches Feedback: FeedbackManager.Play(FeedbackType.Success).
/// Gestaltungsregeln (siehe Docs/Feedback-Recherche.md):
/// - Vibration ist Opt-in (Standard: aus), weil Reizempfindlichkeit bei ADHS/Autismus häufig ist.
/// - Pro Aktion genau ein kurzer Impuls, kein Muster, keine Wiederholung.
/// - Kurz hintereinander ausgelöste Aktionen (z. B. letzte Aufgabe abhaken + Paket fertig) vibrieren nur einmal.
/// - Läuft ohne Szenen-Objekt: der Manager legt sich beim Start selbst an.
/// </summary>
public class FeedbackManager : MonoBehaviour
{
    private const string VibrationKey = "Settings_VibrationEnabled";
    private const int VibrationMilliseconds = 40; // kurzer, leichter Impuls
    private const float MinSecondsBetweenVibrations = 1f;

    private static FeedbackManager instance;

    private bool vibrationEnabled;
    private float lastVibrationTime = -100f;
    private bool reducedMotion;

    /// <summary>Android-Systemeinstellung "Animationen entfernen" (Animationsdauer = 0).</summary>
    public static bool ReducedMotion => Ensure().reducedMotion;

    public static bool IsVibrationEnabled => Ensure().vibrationEnabled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        Ensure();
    }

    private static FeedbackManager Ensure()
    {
        if (instance == null)
        {
            GameObject go = new GameObject("FeedbackManager");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<FeedbackManager>();
        }
        return instance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        vibrationEnabled = PlayerPrefs.GetInt(VibrationKey, 0) == 1; // Standard: aus
        reducedMotion = ReadSystemReducedMotion();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // Nutzer kann die Systemeinstellung ändern, während die App im Hintergrund ist
        if (hasFocus) reducedMotion = ReadSystemReducedMotion();
    }

    public static void SetVibrationEnabled(bool enabled)
    {
        FeedbackManager manager = Ensure();
        manager.vibrationEnabled = enabled;
        PlayerPrefs.SetInt(VibrationKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>Löst das Feedback für eine Aktion aus.</summary>
    public static void Play(FeedbackType type)
    {
        Ensure().PlayInternal(type);
    }

    private void PlayInternal(FeedbackType type)
    {
        // Success und Error fühlen sich gleich an: ein kurzer Impuls.
        // Die Bedeutung kommt aus Toast und Text, nie allein aus der Vibration.
        if (!vibrationEnabled) return;
        if (Time.unscaledTime - lastVibrationTime < MinSecondsBetweenVibrations) return;

        lastVibrationTime = Time.unscaledTime;
        VibrateShort();
    }

    private static void VibrateShort()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
            using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                if (vibrator == null || !vibrator.Call<bool>("hasVibrator")) return;

                if (version.GetStatic<int>("SDK_INT") >= 26)
                {
                    // -1 = DEFAULT_AMPLITUDE (Systemstärke)
                    using (AndroidJavaClass effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                    using (AndroidJavaObject effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", (long)VibrationMilliseconds, -1))
                    {
                        vibrator.Call("vibrate", effect);
                    }
                }
                else
                {
                    vibrator.Call("vibrate", (long)VibrationMilliseconds);
                }
            }
        }
        catch (System.Exception)
        {
            // Handheld.Vibrate() ist die feste, längere Standard-Vibration und dient nur als Rückfall
            Handheld.Vibrate();
        }
#endif
    }

    private static bool ReadSystemReducedMotion()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
            using (AndroidJavaClass settings = new AndroidJavaClass("android.provider.Settings$Global"))
            {
                float scale = settings.CallStatic<float>("getFloat", resolver, "animator_duration_scale", 1f);
                return scale <= 0f;
            }
        }
        catch (System.Exception)
        {
            return false;
        }
#else
        return false;
#endif
    }
}
