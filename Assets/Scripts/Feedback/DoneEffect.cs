using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dezenter Erledigt-Effekt beim Abhaken: ein weicher Schein hinter der Checkbox
/// und wenige kleine Punkte, die nach außen treiben und ausblenden.
/// - Dauer 0,9 s (Vorgabe: höchstens 1,5 s)
/// - weiche Ein-/Ausblendung, kein Blitzen, Deckkraft nie über 45 %
/// - blockiert nichts (raycastTarget aus), Objekt löscht sich selbst
/// - entfällt, wenn Android "Animationen entfernen" aktiv ist
/// </summary>
public class DoneEffect : MonoBehaviour
{
    private const float Duration = 0.9f;
    private const float GlowMaxAlpha = 0.45f;
    private const int DotCount = 6;

    private static readonly Color EffectColor = new Color(1f, 0.82f, 0.4f);

    private static Sprite softSprite;

    private Image glow;
    private Image[] dots;
    private float glowSize;
    private float startTime;

    /// <summary>Spielt den Effekt hinter dem übergebenen Element ab (z. B. der Checkbox).</summary>
    public static void Play(RectTransform anchor)
    {
        if (anchor == null || FeedbackManager.ReducedMotion) return;

        GameObject root = new GameObject("DoneEffect", typeof(RectTransform));
        root.layer = anchor.gameObject.layer;
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.SetParent(anchor, false);
        rect.SetAsFirstSibling(); // hinter dem Häkchen
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;

        // Layout-Gruppen sollen den Effekt ignorieren
        root.AddComponent<LayoutElement>().ignoreLayout = true;

        DoneEffect effect = root.AddComponent<DoneEffect>();
        effect.Build(Mathf.Max(anchor.rect.width, anchor.rect.height, 48f));
    }

    private void Build(float size)
    {
        glowSize = size;
        startTime = Time.unscaledTime;

        glow = NewImage("Glow", size);

        dots = new Image[DotCount];
        for (int i = 0; i < DotCount; i++)
        {
            dots[i] = NewImage("Dot", size * 0.16f);
        }

        Apply(0f);
    }

    private Image NewImage(string imageName, float size)
    {
        GameObject go = new GameObject(imageName, typeof(RectTransform));
        go.layer = gameObject.layer;
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(transform, false);
        rect.sizeDelta = new Vector2(size, size);

        Image image = go.AddComponent<Image>();
        image.sprite = GetSoftSprite();
        image.color = new Color(EffectColor.r, EffectColor.g, EffectColor.b, 0f);
        image.raycastTarget = false; // blockiert keine Eingaben
        return image;
    }

    private void Update()
    {
        float t = (Time.unscaledTime - startTime) / Duration;
        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }
        Apply(t);
    }

    private void Apply(float t)
    {
        // Sanfter Verlauf 0 -> 1 -> 0 (Sinus), kein harter Sprung
        float fade = Mathf.Sin(t * Mathf.PI);

        float scale = Mathf.Lerp(0.8f, 1.8f, EaseOut(t));
        glow.rectTransform.localScale = Vector3.one * scale;
        glow.color = new Color(EffectColor.r, EffectColor.g, EffectColor.b, GlowMaxAlpha * fade);

        float distance = Mathf.Lerp(glowSize * 0.35f, glowSize * 0.95f, EaseOut(t));
        for (int i = 0; i < dots.Length; i++)
        {
            float angle = (i / (float)dots.Length) * Mathf.PI * 2f + 0.5f;
            dots[i].rectTransform.anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
            dots[i].color = new Color(EffectColor.r, EffectColor.g, EffectColor.b, GlowMaxAlpha * fade);
        }
    }

    private static float EaseOut(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }

    // Runder, weich auslaufender Kreis, einmal erzeugt und wiederverwendet
    private static Sprite GetSoftSprite()
    {
        if (softSprite != null) return softSprite;

        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        float radius = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius, radius)) / radius;
                float alpha = Mathf.Clamp01(1f - d);
                alpha *= alpha;
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        texture.Apply();

        softSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        return softSprite;
    }
}
