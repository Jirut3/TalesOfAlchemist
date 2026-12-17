using System;
using UnityEngine;
using UnityEngine.UI;

// หน้าเมนูหลัก
// - กลางจอ: ชื่อเกม ปุ่มเริ่มเกม / วิธีเล่น / ออกจากเกม
// - มุมซ้ายล่าง: ปุ่มเครดิต และปุ่มตั้งค่า (ปรับเสียง รีเซ็ตฉากจบ)
// - มุมขวาบน: เวอร์ชันของเกม  มุมขวาล่าง: จำนวนฉากจบที่ปลดล็อก
public class MainMenu : MonoBehaviour
{
    GameObject root;
    GameObject howToPlay;
    GameObject settings;
    GameObject credits;
    CanvasGroup menuButtons;
    Text endingCountText;
    Text resetButtonText;
    AudioManager audioManager;

    public void Build(Transform canvas, GameConfig config, AudioManager audio, Action onStartGame)
    {
        audioManager = audio;
        root = UIBuilder.CreatePanel(canvas, "MainMenu", Color.clear, Vector2.zero, Vector2.one).gameObject;

        // ชื่อเกมบนป้ายริบบิ้น
        RectTransform titleArea = UIBuilder.CreatePanel(root.transform, "Title", Color.clear, new Vector2(0.20f, 0.64f), new Vector2(0.80f, 0.90f));
        UIBuilder.CreateImage(titleArea, "Ribbon", config.titleRibbon, UIColors.Panel);
        Text title = UIBuilder.CreateText(titleArea, config.gameTitle, 56, UIColors.Highlight, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;
        title.rectTransform.offsetMin = new Vector2(120, 30); // ให้อยู่ในแถบกลางริบบิ้น ไม่ล้นไปที่ปลายริบบิ้น
        title.rectTransform.offsetMax = new Vector2(-120, -10);
        UIBuilder.AddTextOutline(title);

        // ปุ่มทั้งหมดของหน้าเมนูอยู่ในกลุ่มเดียว เพื่อปิดการกดได้พร้อมกันตอนเปิดป๊อปอัป
        menuButtons = UIBuilder.CreatePanel(root.transform, "MenuButtons", Color.clear, Vector2.zero, Vector2.one).gameObject.AddComponent<CanvasGroup>();

        // ปุ่มเมนู
        RectTransform buttons = UIBuilder.CreateListPanel(menuButtons.transform, "Buttons", Color.clear, new Vector2(0.40f, 0.18f), new Vector2(0.60f, 0.60f));
        buttons.GetComponent<VerticalLayoutGroup>().spacing = 20;
        UIBuilder.CreateThemedButton(buttons, "เริ่มเกม", true, 95, () => onStartGame());
        UIBuilder.CreateThemedButton(buttons, "วิธีเล่น", false, 95, () => OpenPopup(howToPlay));
        UIBuilder.CreateThemedButton(buttons, "ออกจากเกม", false, 95, QuitGame);
        foreach (Text text in buttons.GetComponentsInChildren<Text>()) UIBuilder.SetFontSize(text, 36);

        // มุมขวาบน: เวอร์ชัน
        RectTransform versionArea = UIBuilder.CreatePanel(root.transform, "Version", Color.clear, new Vector2(0.80f, 0.93f), new Vector2(0.99f, 0.99f));
        Text version = UIBuilder.CreateText(versionArea, config.versionText, 26, new Color(1f, 1f, 1f, 0.85f), TextAnchor.MiddleRight);
        UIBuilder.AddTextOutline(version);

        // มุมขวาล่าง: ฉากจบที่ปลดล็อก
        RectTransform info = UIBuilder.CreatePanel(root.transform, "EndingCount", UIColors.Panel, new Vector2(0.72f, 0.03f), new Vector2(0.98f, 0.11f));
        UIBuilder.StylePanel(info.GetComponent<Image>());
        endingCountText = UIBuilder.CreateText(info, "", 26, Color.white, TextAnchor.MiddleCenter);
        endingCountText.rectTransform.offsetMin = new Vector2(30, 8);
        endingCountText.rectTransform.offsetMax = new Vector2(-30, -8);
        UIBuilder.AddTextOutline(endingCountText);

        // มุมซ้ายล่าง: เครดิต (บน) และตั้งค่า (ล่าง)
        CreateCornerButton("เครดิต", new Vector2(0.02f, 0.12f), new Vector2(0.17f, 0.20f), () => OpenPopup(credits));
        CreateCornerButton("ตั้งค่า", new Vector2(0.02f, 0.03f), new Vector2(0.17f, 0.11f), OpenSettings);

        BuildHowToPlay(config);
        BuildSettings(config);
        BuildCredits(config);
        Hide();
    }

    // ปุ่มตามธีมที่วางตามตำแหน่งบนจอ (ไม่ได้อยู่ในแผงเรียงอัตโนมัติ)
    Button CreateCornerButton(string label, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform area = UIBuilder.CreatePanel(menuButtons.transform, label, Color.clear, anchorMin, anchorMax);
        Button button = UIBuilder.CreateThemedButton(area, label, false, 0, onClick);
        FillParent(button.GetComponent<RectTransform>());
        return button;
    }

    // ---------- วิธีเล่น ----------

    // ป๊อปอัปวิธีเล่น: ผู้ช่วยประจำร้านอธิบายทีละข้อ
    void BuildHowToPlay(GameConfig config)
    {
        RectTransform page = UIBuilder.CreatePopup(root.transform, "HowToPlay", config.recipeBookPage, new Vector2(0.14f, 0.08f), new Vector2(0.86f, 0.92f), () => ClosePopup(howToPlay));
        howToPlay = page.parent.gameObject;

        RectTransform guideArea = UIBuilder.CreatePanel(page, "Guide", Color.clear, new Vector2(0.05f, 0.22f), new Vector2(0.32f, 0.85f));
        UIBuilder.CreateImage(guideArea, "GuidePortrait", config.guidePortrait, UIColors.Book);

        RectTransform guideNameArea = UIBuilder.CreatePanel(page, "GuideName", Color.clear, new Vector2(0.05f, 0.12f), new Vector2(0.32f, 0.22f));
        Text guideName = UIBuilder.CreateText(guideNameArea, config.guideName, 30, UIColors.Ink, TextAnchor.MiddleCenter);
        guideName.fontStyle = FontStyle.Bold;

        RectTransform titleArea = UIBuilder.CreatePanel(page, "Title", Color.clear, new Vector2(0.34f, 0.78f), new Vector2(0.88f, 0.90f));
        Text title = UIBuilder.CreateText(titleArea, "วิธีเล่น", 40, UIColors.Ink, TextAnchor.MiddleLeft);
        title.fontStyle = FontStyle.Bold;

        // ข้อความวิธีเล่นอยู่ในกรอบของตัวเอง ถ้ายาวเกินจะย่อตัวอักษรลงเอง ไม่ล้นทับปุ่ม
        RectTransform textArea = UIBuilder.CreatePanel(page, "Text", Color.clear, new Vector2(0.34f, 0.18f), new Vector2(0.94f, 0.78f));
        UIBuilder.CreateText(textArea, string.Join("\n\n", config.howToPlayLines.ToArray()), 27, UIColors.Ink, TextAnchor.UpperLeft);

        CreatePopupButton(page, "เข้าใจแล้ว!", new Vector2(0.40f, 0.06f), new Vector2(0.60f, 0.15f), () => ClosePopup(howToPlay));
        UIBuilder.CreateCloseButton(page, config.closeIcon, () => ClosePopup(howToPlay));
    }

    // ---------- ตั้งค่า ----------

    // ป๊อปอัปตั้งค่า: แถบเลื่อนเพลง / เสียงประกอบ และปุ่มรีเซ็ตฉากจบ
    void BuildSettings(GameConfig config)
    {
        RectTransform page = UIBuilder.CreatePopup(root.transform, "Settings", config.recipeBookPage, new Vector2(0.26f, 0.16f), new Vector2(0.74f, 0.84f), CloseSettings);
        settings = page.parent.gameObject;

        RectTransform titleArea = UIBuilder.CreatePanel(page, "Title", Color.clear, new Vector2(0.10f, 0.80f), new Vector2(0.90f, 0.92f));
        Text title = UIBuilder.CreateText(titleArea, "ตั้งค่า", 42, UIColors.Ink, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;

        CreateVolumeRow(page, "เพลง (BGM)", 0.64f, audioManager.musicVolume, audioManager.SetMusicVolume);
        CreateVolumeRow(page, "เสียงประกอบ (SFX)", 0.48f, audioManager.sfxVolume, audioManager.SetSfxVolume);

        Button reset = CreatePopupButton(page, "รีเซ็ตฉากจบที่ปลดล็อก", new Vector2(0.18f, 0.27f), new Vector2(0.82f, 0.39f), ResetEndings);
        resetButtonText = reset.GetComponentInChildren<Text>();
        resetButtonText.color = Color.white;

        CreatePopupButton(page, "ตกลง", new Vector2(0.35f, 0.08f), new Vector2(0.65f, 0.19f), CloseSettings);
        UIBuilder.CreateCloseButton(page, config.closeIcon, CloseSettings);
    }

    // 1 แถว: ชื่อ (ซ้าย) + แถบเลื่อน (ขวา) วางที่ความสูง y ของหน้ากระดาษ
    void CreateVolumeRow(Transform page, string label, float y, float value, UnityEngine.Events.UnityAction<float> onChanged)
    {
        RectTransform labelArea = UIBuilder.CreatePanel(page, label, Color.clear, new Vector2(0.10f, y), new Vector2(0.45f, y + 0.12f));
        Text text = UIBuilder.CreateText(labelArea, label, 30, UIColors.Ink, TextAnchor.MiddleLeft);
        text.fontStyle = FontStyle.Bold;

        RectTransform sliderArea = UIBuilder.CreatePanel(page, label + "Slider", Color.clear, new Vector2(0.47f, y + 0.02f), new Vector2(0.88f, y + 0.10f));
        UIBuilder.CreateSlider(sliderArea, value, onChanged);
    }

    void OpenSettings()
    {
        resetButtonText.text = "รีเซ็ตฉากจบที่ปลดล็อก";
        OpenPopup(settings);
    }

    void CloseSettings()
    {
        audioManager.SaveVolume();
        ClosePopup(settings);
    }

    void ResetEndings()
    {
        EndingScreen.ResetUnlocks();
        resetButtonText.text = "รีเซ็ตเรียบร้อยแล้ว";
        UpdateEndingCount();
    }

    // ---------- เครดิต ----------

    void BuildCredits(GameConfig config)
    {
        RectTransform page = UIBuilder.CreatePopup(root.transform, "Credits", config.recipeBookPage, new Vector2(0.28f, 0.24f), new Vector2(0.72f, 0.76f), () => ClosePopup(credits));
        credits = page.parent.gameObject;

        RectTransform titleArea = UIBuilder.CreatePanel(page, "Title", Color.clear, new Vector2(0.10f, 0.74f), new Vector2(0.90f, 0.90f));
        Text title = UIBuilder.CreateText(titleArea, "เครดิต", 42, UIColors.Ink, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;

        RectTransform textArea = UIBuilder.CreatePanel(page, "Text", Color.clear, new Vector2(0.10f, 0.30f), new Vector2(0.90f, 0.72f));
        Text text = UIBuilder.CreateText(textArea, config.creditText, 34, UIColors.Ink, TextAnchor.MiddleCenter);
        text.lineSpacing = 1.2f;

        CreatePopupButton(page, "ปิด", new Vector2(0.35f, 0.09f), new Vector2(0.65f, 0.24f), () => ClosePopup(credits));
        UIBuilder.CreateCloseButton(page, config.closeIcon, () => ClosePopup(credits));
    }

    // ---------- ส่วนช่วย ----------

    // เปิดป๊อปอัป: ปุ่มเมนูด้านหลังกดไม่ได้ชั่วคราว
    void OpenPopup(GameObject popup)
    {
        menuButtons.interactable = false;
        popup.SetActive(true);
    }

    // ปิดป๊อปอัป: รอสักครู่ก่อนให้ปุ่มเมนูกดได้อีก
    // กันคลิกเดียวกันไปโดนปุ่มที่อยู่ด้านหลังพอดี (เช่น ปุ่ม "ปิด" ทับกับปุ่ม "ออกจากเกม")
    void ClosePopup(GameObject popup)
    {
        popup.SetActive(false);
        CancelInvoke("EnableMenuButtons");
        Invoke("EnableMenuButtons", 0.2f);
    }

    void EnableMenuButtons()
    {
        menuButtons.interactable = true;
    }

    // ปุ่มตามธีมวางตามตำแหน่งในหน้ากระดาษของป๊อปอัป
    Button CreatePopupButton(Transform page, string label, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform area = UIBuilder.CreatePanel(page, label, Color.clear, anchorMin, anchorMax);
        Button button = UIBuilder.CreateThemedButton(area, label, true, 0, onClick);
        FillParent(button.GetComponent<RectTransform>());
        return button;
    }

    static void FillParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    void UpdateEndingCount()
    {
        endingCountText.text = "ฉากจบที่ปลดล็อกแล้ว " + EndingScreen.UnlockedCount() + "/" + EndingScreen.EndingCount;
    }

    public void Show()
    {
        root.SetActive(true);
        howToPlay.SetActive(false);
        settings.SetActive(false);
        credits.SetActive(false);
        menuButtons.interactable = true;
        UpdateEndingCount();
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
