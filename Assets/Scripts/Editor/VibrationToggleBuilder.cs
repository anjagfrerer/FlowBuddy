using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Legt die Vibrations-Zeile als Kopie der Zeile "Notification Sounds" an, damit sie genauso
/// aussieht wie die anderen Einstellungen. In der Settings-Szene:
/// GameObject > FlowBuddy > Vibration Row. Ein früher angelegter "VibrationToggle" wird ersetzt.
/// </summary>
public static class VibrationToggleBuilder
{
    private const string SourceLabel = "Notification Sounds";
    private const string RowName = "Row Vibration";

    [MenuItem("GameObject/FlowBuddy/Vibration Row", false, 12)]
    private static void Create()
    {
        TMP_Text sourceText = null;
        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (text.text == SourceLabel) { sourceText = text; break; }
        }

        if (sourceText == null)
        {
            EditorUtility.DisplayDialog("Vibration Row", "Die Zeile \"" + SourceLabel + "\" wurde nicht gefunden. Bitte die Settings-Szene öffnen.", "OK");
            return;
        }

        Transform row = FindRow(sourceText.transform);
        if (row == null)
        {
            EditorUtility.DisplayDialog("Vibration Row", "Die Zeile konnte nicht bestimmt werden.", "OK");
            return;
        }

        RemoveOldVersions(row);

        GameObject copy = Object.Instantiate(row.gameObject, row.parent);
        Undo.RegisterCreatedObjectUndo(copy, "Create Vibration Row");
        if (PrefabUtility.IsOutermostPrefabInstanceRoot(copy))
        {
            PrefabUtility.UnpackPrefabInstance(copy, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        }
        copy.name = RowName;
        copy.transform.SetSiblingIndex(row.GetSiblingIndex() + 1);

        // Beschriftung
        foreach (TMP_Text text in copy.GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.text != SourceLabel) continue;
            text.text = "Vibration";
            // Text beginnt an derselben Stelle wie bei den anderen Zeilen (sonst zentriert im Textfeld)
            text.alignment = TextAlignmentOptions.MidlineLeft;
        }

        // Alte Verdrahtung entfernen, Vibration einsetzen
        Toggle toggle = copy.GetComponentInChildren<Toggle>(true);
        if (toggle == null)
        {
            Debug.LogWarning("Vibration Row: Kein Toggle in der kopierten Zeile gefunden.");
            return;
        }

        foreach (MonoBehaviour behaviour in toggle.GetComponents<MonoBehaviour>())
        {
            if (behaviour is NotificationToggleConnector || behaviour is NotificationSoundToggleConnector)
            {
                Object.DestroyImmediate(behaviour);
            }
        }

        SerializedObject serializedToggle = new SerializedObject(toggle);
        serializedToggle.FindProperty("onValueChanged.m_PersistentCalls.m_Calls").ClearArray();
        serializedToggle.ApplyModifiedPropertiesWithoutUndo();
        toggle.isOn = false;
        toggle.interactable = true;

        toggle.gameObject.AddComponent<VibrationToggleConnector>();

        // Eigenes Icon verwenden, falls eines im Projekt liegt (sonst bleibt das Icon der Vorlage)
        TrySetIcon(copy.transform);

        MatchLayoutToSource(sourceText, copy);

        EditorSceneManager.MarkSceneDirty(copy.scene);
        Selection.activeGameObject = copy;
    }

    // Eintrag direkt unter dem Container mit Layout-Gruppe (die Zeile mit Icon, Text und Schalter)
    private static Transform FindRow(Transform start)
    {
        Transform current = start;
        while (current.parent != null)
        {
            if (current.parent.GetComponent<VerticalLayoutGroup>() != null) return current;
            current = current.parent;
        }
        return null;
    }

    private static void RemoveOldVersions(Transform sourceRow)
    {
        foreach (VibrationToggleConnector connector in Object.FindObjectsByType<VibrationToggleConnector>(FindObjectsInactive.Include))
        {
            // Ganze frühere Zeile entfernen, bei einem frei platzierten Schalter nur diesen
            Transform root = FindRow(connector.transform);
            if (root == null) root = connector.transform;
            if (root != sourceRow) Undo.DestroyObjectImmediate(root.gameObject);
        }
    }

    // Die Karte verteilt freien Platz gleichmäßig auf Icon, Text und Schalter. Bei einem kurzen Text
    // rutschen Icon und Schalter dadurch nach innen. Deshalb: Breiten von Icon und Schalter fest
    // von der Vorlage übernehmen, der Text bekommt den Rest. Danach den Zeilenabstand angleichen.
    private static void MatchLayoutToSource(TMP_Text sourceText, GameObject copy)
    {
        RectTransform parent = (RectTransform)copy.transform.parent;
        LayoutRebuilder.ForceRebuildLayoutImmediate(parent);

        Transform sourceCard = sourceText.transform.parent;
        TMP_Text copyText = null;
        foreach (TMP_Text text in copy.GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.text == "Vibration") copyText = text;
        }
        if (copyText == null) return;
        Transform copyCard = copyText.transform.parent;

        Transform sourceIcon = sourceCard.Find("Icon");
        Transform copyIcon = copyCard.Find("Icon");
        Toggle sourceToggle = sourceCard.GetComponentInChildren<Toggle>(true);
        Toggle copyToggle = copyCard.GetComponentInChildren<Toggle>(true);
        if (sourceIcon == null || copyIcon == null || sourceToggle == null || copyToggle == null) return;

        HorizontalLayoutGroup group = copyCard.GetComponent<HorizontalLayoutGroup>();
        if (group != null) group.childForceExpandWidth = false;

        SetFixedWidth(copyIcon.gameObject, ((RectTransform)sourceIcon).rect.width);
        SetFixedWidth(copyToggle.gameObject, ((RectTransform)sourceToggle.transform).rect.width);
        LayoutElement textElement = GetOrAddLayoutElement(copyText.gameObject);
        textElement.flexibleWidth = 1f;

        // Abstand zwischen den Karten wie zwischen "Push Notifications" und "Notification Sounds"
        RectTransform pushCard = null;
        foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (text.text == "Push Notifications") { pushCard = text.transform.parent as RectTransform; break; }
        }
        if (pushCard == null) return;

        // Nur mit gültigen Maßen arbeiten, sonst die Höhe der Vorlage unverändert lassen
        Canvas.ForceUpdateCanvases();
        RectTransform sourceRow = (RectTransform)sourceCard.parent;
        RectTransform sourceCardRect = (RectTransform)sourceCard;
        float rowHeight = sourceRow.rect.height;
        float cardHeight = sourceCardRect.rect.height;
        float targetGap = Gap(parent, pushCard, sourceCardRect);
        if (rowHeight <= 1f || cardHeight <= 1f || targetGap < 0f) return;

        // Unter der Karte "Notification Sounds" bleibt in ihrer Zeile freier Platz. Er bestimmt den
        // Abstand zur nächsten Karte. Damit der Abstand wie zwischen "Push Notifications" und
        // "Notification Sounds" ist, rückt die neue Karte um die Differenz nach oben (negativer Innenabstand).
        float slackBelow = SlackBelow(parent, sourceCardRect, sourceRow);
        float padTop = targetGap - slackBelow;
        float height = Mathf.Max(1f, cardHeight + padTop);

        HorizontalLayoutGroup rowGroup = copy.GetComponent<HorizontalLayoutGroup>();
        if (rowGroup != null)
        {
            rowGroup.childAlignment = TextAnchor.UpperLeft;
            rowGroup.padding.top = Mathf.RoundToInt(padTop);
            rowGroup.padding.bottom = 0;
        }

        LayoutElement cardElement = GetOrAddLayoutElement(copyCard.gameObject);
        cardElement.minHeight = cardHeight;
        cardElement.preferredHeight = cardHeight;
        cardElement.flexibleHeight = 0f;

        LayoutElement rowElement = GetOrAddLayoutElement(copy);
        rowElement.minHeight = height;
        rowElement.preferredHeight = height;
        rowElement.flexibleHeight = 0f;
    }

    // Abstand von der Unterkante der Karte bis zur Unterkante ihrer Zeile
    private static float SlackBelow(RectTransform space, RectTransform card, RectTransform row)
    {
        Vector3[] cardCorners = new Vector3[4];
        Vector3[] rowCorners = new Vector3[4];
        card.GetWorldCorners(cardCorners);
        row.GetWorldCorners(rowCorners);
        return space.InverseTransformPoint(cardCorners[0]).y - space.InverseTransformPoint(rowCorners[0]).y;
    }

    // Freier Platz zwischen Unterkante der oberen und Oberkante der unteren Karte
    private static float Gap(RectTransform space, RectTransform upper, RectTransform lower)
    {
        Vector3[] upperCorners = new Vector3[4];
        Vector3[] lowerCorners = new Vector3[4];
        upper.GetWorldCorners(upperCorners);
        lower.GetWorldCorners(lowerCorners);
        return space.InverseTransformPoint(upperCorners[0]).y - space.InverseTransformPoint(lowerCorners[1]).y;
    }

    private static void SetFixedWidth(GameObject target, float width)
    {
        LayoutElement element = GetOrAddLayoutElement(target);
        element.minWidth = width;
        element.preferredWidth = width;
        element.flexibleWidth = 0f;
    }

    private static LayoutElement GetOrAddLayoutElement(GameObject target)
    {
        LayoutElement element = target.GetComponent<LayoutElement>();
        return element != null ? element : target.AddComponent<LayoutElement>();
    }

    private static void TrySetIcon(Transform copy)
    {
        string[] guids = AssetDatabase.FindAssets("vibration t:Sprite");
        if (guids.Length == 0) return;

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guids[0]));
        foreach (Image image in copy.GetComponentsInChildren<Image>(true))
        {
            // Das Bild liegt im Child unter "Icon"
            if (sprite != null && image.transform.parent != null && image.transform.parent.name == "Icon") image.sprite = sprite;
        }
    }
}
