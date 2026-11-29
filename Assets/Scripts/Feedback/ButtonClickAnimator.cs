using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Einheitliche, kleine Klick-Animation für alle Buttons (Skalierung auf 95 % in 0,1 s).
/// Eine einzige Komponente, die sich beim Start selbst anlegt: Sie reagiert auf den Tipp
/// und sucht den Button darunter. Dadurch gilt sie automatisch auch für Prefabs,
/// zur Laufzeit erzeugte Buttons und Buttons in später aktivierten Panels,
/// ohne dass Szenen oder Prefabs geändert werden müssen.
/// Kein Blinken, keine Farbwechsel, nur eine kurze, ruhige Bewegung.
/// </summary>
public class ButtonClickAnimator : MonoBehaviour
{
    private const float PressedScale = 0.95f;
    private const float Duration = 0.1f; // höchstens 150 ms

    private readonly List<RaycastResult> hits = new List<RaycastResult>();

    private Transform target;
    private Vector3 baseScale;
    private float factor = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        GameObject go = new GameObject("ButtonClickAnimator");
        DontDestroyOnLoad(go);
        go.AddComponent<ButtonClickAnimator>();
    }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        if (target == null && pointer.press.wasPressedThisFrame)
        {
            Begin(pointer.position.ReadValue());
        }

        if (target == null) return;

        // Panel wurde durch den Klick ausgeblendet: Skalierung sofort zurücksetzen
        if (!target.gameObject.activeInHierarchy)
        {
            target.localScale = baseScale;
            target = null;
            return;
        }

        bool pressed = pointer.press.isPressed;
        float goal = pressed ? PressedScale : 1f;
        float step = (1f - PressedScale) / Duration * Time.unscaledDeltaTime;
        factor = Mathf.MoveTowards(factor, goal, step);
        target.localScale = baseScale * factor;

        if (!pressed && Mathf.Approximately(factor, 1f))
        {
            target.localScale = baseScale;
            target = null;
        }
    }

    private void Begin(Vector2 position)
    {
        if (FeedbackManager.ReducedMotion) return; // Systemeinstellung "Animationen entfernen"

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return;

        hits.Clear();
        eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = position }, hits);
        if (hits.Count == 0) return;

        // Nur das oberste Element zählt, ein Button hinter einem Popup bleibt ruhig
        Button button = hits[0].gameObject.GetComponentInParent<Button>();
        if (button == null || !button.IsInteractable()) return;

        target = button.transform;
        baseScale = target.localScale;
        factor = 1f;
    }

    private void OnDisable()
    {
        if (target != null) target.localScale = baseScale;
    }
}
