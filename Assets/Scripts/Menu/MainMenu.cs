using System;
using UnityEngine;
using UnityEngine.UI;

// หน้าเมนูหลัก: ชื่อเกม ปุ่มเริ่มเกม / วิธีเล่น / ออกจากเกม และจำนวนฉากจบที่ปลดล็อกแล้ว
public class MainMenu : MonoBehaviour
{
    GameObject root;
    GameObject howToPlay;
    Text endingCountText;

    public void Build(Transform canvas, GameConfig config, Action onStartGame)
    {
        root = UIBuilder.CreatePanel(canvas, "MainMenu", Color.clear, Vector2.zero, Vector2.one).gameObject;

        // ชื่อเกมบนป้ายริบบิ้น
        RectTransform titleArea = UIBuilder.CreatePanel(root.transform, "Title", Color.clear, new Vector2(0.20f, 0.66f), new Vector2(0.80f, 0.90f));
        UIBuilder.CreateImage(titleArea, "Ribbon", config.titleRibbon, UIColors.Panel);
        Text title = UIBuilder.CreateText(titleArea, config.gameTitle, 52, UIColors.Highlight, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;
        title.rectTransform.offsetMin = new Vector2(20, 24); // ขยับขึ้นให้อยู่กลางแถบริบบิ้น
        UIBuilder.AddTextOutline(title);

        RectTransform subtitleArea = UIBuilder.CreatePanel(root.transform, "Subtitle", Color.clear, new Vector2(0.20f, 0.58f), new Vector2(0.80f, 0.67f));
        Text subtitle = UIBuilder.CreateText(subtitleArea, config.shopName, 38, Color.white, TextAnchor.MiddleCenter);
        UIBuilder.AddTextOutline(subtitle);

        // ปุ่มเมนู
        RectTransform buttons = UIBuilder.CreateListPanel(root.transform, "Buttons", Color.clear, new Vector2(0.40f, 0.17f), new Vector2(0.60f, 0.56f));
        buttons.GetComponent<VerticalLayoutGroup>().spacing = 20;
        UIBuilder.CreateThemedButton(buttons, "เริ่มเกม", true, 95, () => onStartGame());
        UIBuilder.CreateThemedButton(buttons, "วิธีเล่น", false, 95, () => howToPlay.SetActive(true));
        UIBuilder.CreateThemedButton(buttons, "ออกจากเกม", false, 95, QuitGame);
        foreach (Text text in buttons.GetComponentsInChildren<Text>()) text.fontSize = 36;

        // มุมขวาล่าง: ฉากจบที่ปลดล็อก
        RectTransform info = UIBuilder.CreatePanel(root.transform, "EndingCount", UIColors.Panel, new Vector2(0.72f, 0.03f), new Vector2(0.98f, 0.11f));
        UIBuilder.StylePanel(info.GetComponent<Image>());
        endingCountText = UIBuilder.CreateText(info, "", 26, Color.white, TextAnchor.MiddleCenter);
        UIBuilder.AddTextOutline(endingCountText);

        BuildHowToPlay(config);
        Hide();
    }

    // ป๊อปอัปวิธีเล่น: ผู้ช่วยประจำร้านอธิบายทีละข้อ
    void BuildHowToPlay(GameConfig config)
    {
        RectTransform page = UIBuilder.CreatePopup(root.transform, "HowToPlay", config.recipeBookPage, new Vector2(0.14f, 0.08f), new Vector2(0.86f, 0.92f), CloseHowToPlay);
        howToPlay = page.parent.gameObject;

        RectTransform guideArea = UIBuilder.CreatePanel(page, "Guide", Color.clear, new Vector2(0.05f, 0.22f), new Vector2(0.32f, 0.85f));
        UIBuilder.CreateImage(guideArea, "GuidePortrait", config.guidePortrait, UIColors.Book);

        RectTransform guideNameArea = UIBuilder.CreatePanel(page, "GuideName", Color.clear, new Vector2(0.05f, 0.12f), new Vector2(0.32f, 0.22f));
        Text guideName = UIBuilder.CreateText(guideNameArea, config.guideName, 30, UIColors.Ink, TextAnchor.MiddleCenter);
        guideName.fontStyle = FontStyle.Bold;

        RectTransform textArea = UIBuilder.CreatePanel(page, "Text", Color.clear, new Vector2(0.34f, 0.20f), new Vector2(0.94f, 0.88f));
        Text title = UIBuilder.CreateText(textArea, "วิธีเล่น", 40, UIColors.Ink, TextAnchor.UpperLeft);
        title.fontStyle = FontStyle.Bold;

        Text lines = UIBuilder.CreateText(textArea, string.Join("\n\n", config.howToPlayLines.ToArray()), 27, UIColors.Ink, TextAnchor.UpperLeft);
        lines.rectTransform.offsetMax = new Vector2(-20, -70); // เว้นที่ให้หัวข้อ

        RectTransform okArea = UIBuilder.CreatePanel(page, "OkButton", Color.clear, new Vector2(0.40f, 0.07f), new Vector2(0.60f, 0.16f));
        Button ok = UIBuilder.CreateThemedButton(okArea, "เข้าใจแล้ว!", true, 0, CloseHowToPlay);
        RectTransform okRect = ok.GetComponent<RectTransform>();
        okRect.anchorMin = Vector2.zero;
        okRect.anchorMax = Vector2.one;
        okRect.offsetMin = Vector2.zero;
        okRect.offsetMax = Vector2.zero;

        UIBuilder.CreateCloseButton(page, config.closeIcon, CloseHowToPlay);
    }

    void CloseHowToPlay()
    {
        howToPlay.SetActive(false);
    }

    public void Show()
    {
        root.SetActive(true);
        howToPlay.SetActive(false);
        endingCountText.text = "ฉากจบที่ปลดล็อกแล้ว " + EndingScreen.UnlockedCount() + "/" + EndingScreen.EndingCount;
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // ใน Editor ให้หยุดเล่นแทน
#else
        Application.Quit();
#endif
    }
}
