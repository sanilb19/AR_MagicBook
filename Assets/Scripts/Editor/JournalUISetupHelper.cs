using UnityEngine;
using UnityEngine.UI;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;

public class JournalUISetupHelper : EditorWindow
{
    [MenuItem("Tools/Companion Adventure/Create Journal UI")]
    public static void CreateJournalUI()
    {
        Canvas existingCanvas = FindObjectOfType<Canvas>();
        if (existingCanvas != null && existingCanvas.name.Contains("Journal"))
        {
            bool replace = EditorUtility.DisplayDialog(
                "Journal UI Exists",
                "A Journal UI canvas already exists. Replace it?",
                "Replace", "Cancel"
            );

            if (replace)
            {
                DestroyImmediate(existingCanvas.gameObject);
            }
            else
            {
                return;
            }
        }

        GameObject canvasObj = new GameObject("JournalCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject panel = CreatePanel(canvasObj.transform, "JournalPanel");
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(600, 800);
        panelRect.anchoredPosition = Vector2.zero;

        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0.1f, 0.1f, 0.2f, 0.9f);

        GameObject title = CreateText(panel.transform, "TitleText", "Adventure Journal", 48);
        PositionAtTop(title, -50, 500, 80);

        GameObject invDisplay = CreatePanel(panel.transform, "InventoryDisplay");
        PositionAtTop(invDisplay, -140, 500, 60);
        HorizontalLayoutGroup hlg = invDisplay.AddComponent<HorizontalLayoutGroup>();
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;
        hlg.spacing = 20;
        invDisplay.GetComponent<Image>().color = new Color(1, 1, 1, 0);

        GameObject coinText = CreateText(invDisplay.transform, "CoinText", "Coins: 0", 32);
        GameObject treatText = CreateText(invDisplay.transform, "TreatText", "Treats: 0", 32);

        GameObject buttonsContainer = CreatePanel(panel.transform, "ButtonsContainer");
        RectTransform buttonContainerRect = buttonsContainer.GetComponent<RectTransform>();
        buttonContainerRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonContainerRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonContainerRect.sizeDelta = new Vector2(500, 500);
        buttonContainerRect.anchoredPosition = new Vector2(0, -50);
        buttonsContainer.GetComponent<Image>().color = new Color(1, 1, 1, 0);

        VerticalLayoutGroup vlg = buttonsContainer.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 15;
        vlg.childForceExpandWidth = true;
        vlg.childControlHeight = true;

        CreateButton(buttonsContainer.transform, "ContinueButton", "Continue");
        CreateButton(buttonsContainer.transform, "GiveTreatButton", "Give a Treat");
        CreateButton(buttonsContainer.transform, "DoTaskButton", "Do a Task");
        CreateButton(buttonsContainer.transform, "LearnButton", "Learn Something");
        CreateButton(buttonsContainer.transform, "AnswerButton", "Answer/Share");

        JournalUI journalUI = canvasObj.AddComponent<JournalUI>();
        journalUI.journalPanel = panel;
        journalUI.coinText = coinText.GetComponent<TextMeshProUGUI>();
        journalUI.treatText = treatText.GetComponent<TextMeshProUGUI>();
        journalUI.continueButton = buttonsContainer.transform.Find("ContinueButton").GetComponent<Button>();
        journalUI.giveTreatButton = buttonsContainer.transform.Find("GiveTreatButton").GetComponent<Button>();
        journalUI.doTaskButton = buttonsContainer.transform.Find("DoTaskButton").GetComponent<Button>();
        journalUI.learnButton = buttonsContainer.transform.Find("LearnButton").GetComponent<Button>();
        journalUI.answerButton = buttonsContainer.transform.Find("AnswerButton").GetComponent<Button>();

        Selection.activeGameObject = canvasObj;

        Debug.Log("✅ Journal UI created successfully! Configure JournalUI component references if needed.");
    }

    private static GameObject CreatePanel(Transform parent, string name)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        panel.AddComponent<RectTransform>();
        panel.AddComponent<CanvasRenderer>();
        panel.AddComponent<Image>();
        return panel;
    }

    private static GameObject CreateText(Transform parent, string name, string text, int fontSize)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        RectTransform rect = textObj.AddComponent<RectTransform>();
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return textObj;
    }

    private static GameObject CreateButton(Transform parent, string name, string text)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);
        RectTransform rect = buttonObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(200, 60);

        Image img = buttonObj.AddComponent<Image>();
        img.color = new Color(0.2f, 0.6f, 1f, 1f);

        Button btn = buttonObj.AddComponent<Button>();

        GameObject textObj = new GameObject("Text (TMP)");
        textObj.transform.SetParent(buttonObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 28;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return buttonObj;
    }

    private static void PositionAtTop(GameObject obj, float yPos, float width, float height)
    {
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(0, yPos);
    }
}
#endif
