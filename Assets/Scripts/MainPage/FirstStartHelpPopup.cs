using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Hinweis-Popup, das nur beim allerersten Öffnen der Hauptseite erscheint.
/// Es erklärt, dass jede Seite oben rechts einen Info-Button hat, der alle Funktionen der Seite beschreibt.
/// Die Oberfläche wird beim Laden der Hauptseite selbst aufgebaut. Der Zustand "schon gesehen"
/// wird lokal in den App-Daten gespeichert.
/// </summary>
public class FirstStartHelpPopup : MonoBehaviour
{
    private const string MainPageSceneName = "3 MainPage";

    private const string Title = "Not sure what to do?";
    private const string Body =
        "Every page has an info button in the top right corner. It is the one that is lit up here.\n\n" +
        "Tap it to see what you can do on that page. " +
        "It is always in the same place, and you can open it as often as you like.";
    private const string ButtonLabel = "Got it";

    // FlowBuddy-Farben (wie Info-Button, Energy-Widget und Text in der App)
    private static readonly Color PanelColor = new Color(0.9607843f, 0.96862745f, 0.972549f, 1f);   // #F5F7F8
    private static readonly Color DimColor = new Color(0.11372549f, 0.12941177f, 0.14509805f, 0.6f);  // #1D2125, durchscheinend
    private static readonly Color TextColor = new Color(0.11372549f, 0.12941177f, 0.14509805f, 1f);   // #1D2125
    private static readonly Color AccentColor = new Color(0f, 0.35686275f, 0.49803922f, 1f);          // #005B7F
    private const float SideMargin = 60f; // Abstand zum Bildschirmrand, in Referenz-Pixeln
    private const float HolePadding = 24f; // Freier Bereich um den Info-Button
    private const float RingWidth = 6f;    // Heller Rand um den Kreis (ruhig, kein Blinken)
    private const string InfoButtonName = "Info Button";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        // Die erste Szene ist beim Start schon geladen
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != MainPageSceneName) return;
        new GameObject("FirstStartHelpPopup").AddComponent<FirstStartHelpPopup>();
    }

    private GameObject popupRoot;

    private void Start()
    {
        if (DataManager.Instance == null || DataManager.Instance.appData == null) { Destroy(gameObject); return; }
        if (DataManager.Instance.appData.helpHintSeen) { Destroy(gameObject); return; }

        StartCoroutine(BuildAfterLayout());
    }

    // Eine Runde warten, damit das Layout der Seite fertig ist und die Position des Info-Buttons stimmt
    private System.Collections.IEnumerator BuildAfterLayout()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        Build();
    }

    // Der Info-Button der aktuell sichtbaren Seite (Name aus dem Prefab, auch bei "Info Button (1)")
    private static RectTransform FindInfoButton()
    {
        foreach (RectTransform rect in FindObjectsByType<RectTransform>(FindObjectsInactive.Exclude))
        {
            if (rect.name.StartsWith(InfoButtonName) && rect.gameObject.scene.name == MainPageSceneName) return rect;
        }
        return null;
    }

    private void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // über allem anderen
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        // Unsichtbare Fläche über dem ganzen Bildschirm, blockiert Klicks auf die Seite dahinter
        popupRoot = CreateImage("Root", transform, Color.clear);
        RectTransform rootRect = (RectTransform)popupRoot.transform;
        Stretch(rootRect);
        Canvas.ForceUpdateCanvases(); // sonst ist die Größe des neuen Canvas noch 0

        BuildDim(rootRect);

        GameObject panel = CreateImage("Panel", popupRoot.transform, PanelColor);
        RectTransform panelRect = (RectTransform)panel.transform;
        // Volle Breite abzüglich Rand links und rechts, in der Höhe mittig (Höhe bestimmt der Inhalt)
        panelRect.anchorMin = new Vector2(0f, 0.5f);
        panelRect.anchorMax = new Vector2(1f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.offsetMin = new Vector2(SideMargin, 0f);
        panelRect.offsetMax = new Vector2(-SideMargin, 0f);

        VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(60, 60, 60, 60);
        layout.spacing = 40;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        panel.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        CreateText("Title", panel.transform, Title, 60f, FontStyles.Bold, TextAlignmentOptions.Center).color = AccentColor;
        CreateText("Body", panel.transform, Body, 48f, FontStyles.Normal, TextAlignmentOptions.Left);

        GameObject button = CreateImage("Button", panel.transform, AccentColor);
        LayoutElement buttonSize = button.AddComponent<LayoutElement>();
        buttonSize.minHeight = 150; // deutlich über 48 dp
        buttonSize.preferredHeight = 150;
        Button buttonComponent = button.AddComponent<Button>();
        buttonComponent.targetGraphic = button.GetComponent<Image>();
        buttonComponent.onClick.AddListener(Close);

        TextMeshProUGUI label = CreateText("Label", button.transform, ButtonLabel, 52f, FontStyles.Bold, TextAlignmentOptions.Center);
        label.color = PanelColor;
        Stretch((RectTransform)label.transform);
        label.GetComponent<LayoutElement>().ignoreLayout = true;
    }

    // Abdunklung mit einem freien, runden Bereich um den Info-Button, damit man sieht, welcher Button gemeint ist.
    // Ohne gefundenen Button wird alles gleichmäßig abgedunkelt.
    private void BuildDim(RectTransform root)
    {
        RectTransform target = FindInfoButton();
        Rect area = root.rect;

        if (target == null)
        {
            PlaceRect(CreateImage("Dim", root, DimColor), area.xMin, area.yMin, area.xMax, area.yMax);
            return;
        }

        // Ecken des Buttons in Koordinaten dieses Canvas umrechnen
        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);
        Canvas targetCanvas = target.GetComponentInParent<Canvas>().rootCanvas;
        Camera cam = targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCanvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(root, RectTransformUtility.WorldToScreenPoint(cam, corners[0]), null, out Vector2 min);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(root, RectTransformUtility.WorldToScreenPoint(cam, corners[2]), null, out Vector2 max);

        // Kreis um die Mitte des Buttons, groß genug für den ganzen Button plus Abstand
        Vector2 center = (min + max) * 0.5f;
        float radius = Vector2.Distance(min, max) * 0.5f + HolePadding + RingWidth;
        float left = center.x - radius;
        float right = center.x + radius;
        float bottom = center.y - radius;
        float top = center.y + radius;

        // Vier dunkle Flächen rundherum, in der Mitte liegt ein Quadrat mit rundem Loch und hellem Rand
        PlaceRect(CreateImage("Dim Top", root, DimColor), area.xMin, top, area.xMax, area.yMax);
        PlaceRect(CreateImage("Dim Bottom", root, DimColor), area.xMin, area.yMin, area.xMax, bottom);
        PlaceRect(CreateImage("Dim Left", root, DimColor), area.xMin, bottom, left, top);
        PlaceRect(CreateImage("Dim Right", root, DimColor), right, bottom, area.xMax, top);

        GameObject circle = CreateImage("Dim Circle", root, Color.white);
        circle.GetComponent<Image>().sprite = CreateCircleSprite(radius);
        PlaceRect(circle, left, bottom, right, top);
    }

    // Quadrat: außen abgedunkelt, innen ein freier Kreis mit hellem Rand (weich geglättet)
    private Sprite CreateCircleSprite(float radius)
    {
        const int size = 256;
        float half = size * 0.5f;
        float ringPixels = Mathf.Max(2f, size * RingWidth / (2f * radius)); // Randdicke in Textur-Pixeln
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                float outer = Mathf.Clamp01(half - d);                  // 1 innerhalb des Kreises, 0 außerhalb
                float inner = Mathf.Clamp01(half - ringPixels - d);     // 1 im freien Bereich
                Color color = Color.Lerp(DimColor, PanelColor, outer);  // außen dunkel, am Rand hell
                color.a = Mathf.Lerp(DimColor.a, 1f, outer) * (1f - inner);
                texture.SetPixel(x, y, color);
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    // Setzt ein Rechteck anhand seiner Ränder (Koordinaten wie im Root, Mitte = 0)
    private static void PlaceRect(GameObject go, float xMin, float yMin, float xMax, float yMax)
    {
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(Mathf.Max(0f, xMax - xMin), Mathf.Max(0f, yMax - yMin));
        rect.anchoredPosition = new Vector2((xMin + xMax) * 0.5f, (yMin + yMax) * 0.5f);
    }

    // Beim Schließen merken: nie wieder zeigen
    private void Close()
    {
        DataManager.Instance.appData.helpHintSeen = true;
        DataManager.Instance.SaveData();
        Destroy(gameObject);
    }

    private static GameObject CreateImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, FontStyles style, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.alignment = alignment;
        tmp.color = TextColor;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        // Schriftart wie in den Einstellungen gewählt, Größe wie beim festen Text-Maßstab (42/48)
        float factor = 1f;
        if (AccessibilityManager.Instance != null)
        {
            TMP_FontAsset font = AccessibilityManager.Instance.GetCurrentFont();
            if (font != null) tmp.font = font;
            factor = AccessibilityManager.Instance.GetCurrentFontFactor();
        }
        tmp.fontSize = size * (42f / 48f) * factor;
        return tmp;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
