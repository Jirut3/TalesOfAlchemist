using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// หน้าฉากจบแบบเกมทางเลือก (Choice-Based)
// 1) แถบชื่อฉากจบด้านบน ระหว่างที่บทบรรยายฉากจบเล่นในกล่องบทพูด
// 2) บทสรุป: ผู้เล่นให้ยาอะไรกับลูกค้าแต่ละคน, คะแนนรวม, ฉากจบที่ปลดล็อกแล้ว, ปุ่มเล่นอีกครั้ง / กลับเมนูหลัก
public class EndingScreen : MonoBehaviour
{
    public const int EndingCount = 2;

    // บันทึกว่าเคยเห็นฉากจบไหนแล้ว (เก็บในเครื่อง อยู่ข้ามการปิดเกม)
    const string GoodEndingKey = "TalesOfAlchemist.Ending.Good";
    const string BadEndingKey = "TalesOfAlchemist.Ending.Bad";

    GameObject root;
    Text titleText;
    RectTransform summaryPanel;
    GameConfig config;
    Action onPlayAgain;
    Action onMainMenu;

    public void Build(Transform canvas, GameConfig gameConfig, Action playAgain, Action backToMenu)
    {
        config = gameConfig;
        onPlayAgain = playAgain;
        onMainMenu = backToMenu;

        root = UIBuilder.CreatePanel(canvas, "EndingScreen", Color.clear, Vector2.zero, Vector2.one).gameObject;

        // แถบชื่อฉากจบ
        RectTransform banner = UIBuilder.CreatePanel(root.transform, "EndingBanner", UIColors.Panel, new Vector2(0.15f, 0.83f), new Vector2(0.85f, 0.98f));
        UIBuilder.StylePanel(banner.GetComponent<Image>());
        titleText = UIBuilder.CreateText(banner, "", 48, UIColors.Highlight, TextAnchor.MiddleCenter);
        UIBuilder.AddTextOutline(titleText);

        // บทสรุปบนกระดาษ
        summaryPanel = UIBuilder.CreateListPanel(root.transform, "Summary", UIColors.Parchment, new Vector2(0.17f, 0.05f), new Vector2(0.83f, 0.80f));
        UIBuilder.SetSprite(summaryPanel.GetComponent<Image>(), config.recipeBookPage, UIColors.Parchment);
        summaryPanel.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(70, 70, 55, 55);

        Hide();
    }

    // ---------- บันทึกฉากจบ ----------

    public static void Unlock(bool isGoodEnding)
    {
        PlayerPrefs.SetInt(isGoodEnding ? GoodEndingKey : BadEndingKey, 1);
        PlayerPrefs.Save();
    }

    public static bool IsUnlocked(bool isGoodEnding)
    {
        return PlayerPrefs.GetInt(isGoodEnding ? GoodEndingKey : BadEndingKey, 0) == 1;
    }

    // ลบบันทึกฉากจบทั้งหมด (ปุ่มในหน้าตั้งค่า)
    public static void ResetUnlocks()
    {
        PlayerPrefs.DeleteKey(GoodEndingKey);
        PlayerPrefs.DeleteKey(BadEndingKey);
        PlayerPrefs.Save();
    }

    public static int UnlockedCount()
    {
        int count = 0;
        if (IsUnlocked(true)) count++;
        if (IsUnlocked(false)) count++;
        return count;
    }

    // ---------- แสดงผล ----------

    // ขั้นที่ 1: แสดงชื่อฉากจบ (บทบรรยายเล่นในกล่องบทพูดของ GameManager)
    public void ShowTitle(bool isGoodEnding)
    {
        root.SetActive(true);
        summaryPanel.gameObject.SetActive(false);

        int endingNumber = isGoodEnding ? 1 : 2;
        string endingTitle = isGoodEnding ? config.goodEndingTitle : config.badEndingTitle;
        titleText.text = "<size=26>— ฉากจบที่ " + endingNumber + " —</size>\n" + endingTitle;
    }

    // ขั้นที่ 2: บทสรุปการตัดสินใจ
    public void ShowSummary(List<CustomerResult> results, int score, int maxScore)
    {
        summaryPanel.gameObject.SetActive(true);
        UIBuilder.ClearChildren(summaryPanel);

        Text heading = UIBuilder.CreateLabel(summaryPanel, "บทสรุปการตัดสินใจของคุณ", 36, 55);
        heading.color = UIColors.Ink;
        heading.fontStyle = FontStyle.Bold;

        // แถวลูกค้าย่อความสูงลงเมื่อมีลูกค้าหลายคน
        float rowHeight = Mathf.Min(105f, 330f / Mathf.Max(1, results.Count));
        foreach (CustomerResult result in results)
        {
            CreateResultRow(result, rowHeight);
        }

        Text scoreText = UIBuilder.CreateLabel(summaryPanel, "คะแนนรวม " + score + " / " + maxScore + "   (เกณฑ์ผ่าน " + config.passScore + ")", 30, 50);
        scoreText.color = UIColors.Ink;

        string good = IsUnlocked(true) ? config.goodEndingTitle : "???";
        string bad = IsUnlocked(false) ? config.badEndingTitle : "???";
        Text unlockedText = UIBuilder.CreateLabel(summaryPanel, "ฉากจบที่ปลดล็อกแล้ว " + UnlockedCount() + "/" + EndingCount + ":  1. " + good + "   2. " + bad, 24, 45);
        unlockedText.color = UIColors.Ink;

        RectTransform buttons = UIBuilder.CreateRow(summaryPanel, 70);
        UIBuilder.CreateThemedButton(buttons, "เล่นอีกครั้ง", true, 70, () => onPlayAgain());
        UIBuilder.CreateThemedButton(buttons, "กลับเมนูหลัก", false, 70, () => onMainMenu());
    }

    // 1 แถว: [รูปลูกค้า] ชื่อ · สถานการณ์ / ยาที่ให้ และผล [รูปยาที่ให้]
    void CreateResultRow(CustomerResult result, float height)
    {
        RectTransform row = UIBuilder.CreatePanel(summaryPanel, result.customer.customerName, UIColors.BookRow, Vector2.zero, Vector2.one);
        LayoutElement rowLayout = row.gameObject.AddComponent<LayoutElement>();
        rowLayout.minHeight = height;
        rowLayout.preferredHeight = height;

        HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(10, 10, 6, 6);
        layout.spacing = 15;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        float imageSize = height - 12;
        Sprite face = result.situation.portrait != null ? result.situation.portrait : result.customer.portrait;
        UIBuilder.CreateLayoutImage(row, face, result.customer.placeholderColor, imageSize, imageSize);

        string given = result.givenPotion != null ? result.givenPotion.potionName : "ยาที่ผิดสูตร";
        string verdict = result.isCorrect
            ? "<color=#2E7D32><b>ถูกต้อง +" + result.customer.scoreIfCorrect + "</b></color>"
            : "<color=#B23A3A><b>ยังไม่ใช่</b></color> ที่ต้องการคือ " + result.situation.correctRecipe.potionName;

        Text info = UIBuilder.CreateText(row, "", 24, UIColors.Ink, TextAnchor.MiddleLeft);
        info.text = "<b>" + result.customer.customerName + "</b> · " + result.situation.situationName + "\n"
                  + "คุณให้ " + given + " — " + verdict;
        LayoutElement infoLayout = info.gameObject.AddComponent<LayoutElement>();
        infoLayout.flexibleWidth = 1;

        Sprite potion = result.givenPotion != null ? result.givenPotion.potionIcon : config.failedPotionIcon;
        UIBuilder.CreateLayoutImage(row, potion, UIColors.Slot, imageSize, imageSize);
    }

    public void Hide()
    {
        root.SetActive(false);
    }
}
