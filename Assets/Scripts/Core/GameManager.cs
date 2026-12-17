using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ควบคุมลำดับของเกม: คิวลูกค้า, คะแนนรวม, ตัดสินฉากจบ
// ลูกค้าเข้าร้าน (สุ่มสถานการณ์) → เล่าปัญหา → ถามคำถาม → ปรุงยา → ยื่นยา → ลูกค้าคนถัดไป → ฉากจบ
public class GameManager : MonoBehaviour
{
    [Tooltip("ข้อมูลเกมทั้งหมด (ลูกค้า วัตถุดิบ สูตรยา เกณฑ์คะแนน)")]
    public GameConfig config;

    [Tooltip("ฟอนต์ภาษาไทย (.ttf) เว้นว่างได้ จะใช้ฟอนต์ไทยของ Windows แทน")]
    public Font thaiFont;

    // ระบบย่อย (สร้างตอนเริ่มเกม)
    DialogueBox dialogueBox;
    CustomerView customerView;
    CraftingPanel craftingPanel;
    RecipeBook recipeBook;

    // UI ที่ GameManager ดูแลเอง
    Image backgroundImage;
    Text customerCountText;
    Text scoreText;
    RectTransform choicePanel;

    // สถานะของเกม
    int customerIndex;
    int totalScore;
    CustomerData currentCustomer;
    CustomerSituation currentSituation;

    void Start()
    {
        if (!IsConfigValid()) return;

        UIBuilder.font = thaiFont != null
            ? thaiFont
            : Font.CreateDynamicFontFromOSFont(new[] { "Leelawadee UI", "Tahoma" }, 32);

        BuildUI();
        StartGame();
    }

    bool IsConfigValid()
    {
        if (config == null)
        {
            Debug.LogError("GameManager: ลากไฟล์ GameConfig ใส่ช่อง Config ก่อน");
            return false;
        }
        if (config.customers.Count == 0 || config.ingredients.Count == 0 || config.recipes.Count == 0)
        {
            Debug.LogError("GameConfig: ต้องมีลูกค้า วัตถุดิบ และสูตรยาอย่างละ 1 ขึ้นไป");
            return false;
        }
        foreach (CustomerData customer in config.customers)
        {
            if (customer == null || customer.situations.Count == 0)
            {
                Debug.LogError("GameConfig: มีลูกค้าที่ว่างอยู่ หรือยังไม่มีสถานการณ์");
                return false;
            }
            foreach (CustomerSituation situation in customer.situations)
            {
                if (situation.correctRecipe == null)
                {
                    Debug.LogError("ลูกค้า " + customer.customerName + ": สถานการณ์ \"" + situation.situationName + "\" ยังไม่ได้ใส่ยาที่ถูกต้อง");
                    return false;
                }
            }
        }
        return true;
    }

    void BuildUI()
    {
        Transform canvas = UIBuilder.CreateCanvas();
        backgroundImage = UIBuilder.CreatePanel(canvas, "Background", UIColors.Background, Vector2.zero, Vector2.one).GetComponent<Image>();

        // แถบบน: ชื่อร้าน ลำดับลูกค้า คะแนน
        RectTransform topBar = UIBuilder.CreatePanel(canvas, "TopBar", UIColors.Panel, new Vector2(0f, 0.92f), Vector2.one);
        UIBuilder.CreateText(topBar, config.shopName, 36, Color.white, TextAnchor.MiddleLeft);
        customerCountText = UIBuilder.CreateText(topBar, "", 30, Color.white, TextAnchor.MiddleCenter);
        scoreText = UIBuilder.CreateText(topBar, "", 36, Color.white, TextAnchor.MiddleRight);

        // สร้างระบบย่อย (เรียงตามลำดับที่ต้องวาดทับกัน)
        customerView = gameObject.AddComponent<CustomerView>();
        customerView.Build(canvas);

        choicePanel = UIBuilder.CreateListPanel(canvas, "ChoicePanel", UIColors.Panel, new Vector2(0.45f, 0.35f), new Vector2(0.97f, 0.90f));

        dialogueBox = gameObject.AddComponent<DialogueBox>();
        dialogueBox.Build(canvas);

        // ตำรายาสร้างทีหลังสุด เพื่อให้เปิดทับทุกอย่าง
        recipeBook = gameObject.AddComponent<RecipeBook>();
        recipeBook.Build(canvas, config);

        craftingPanel = gameObject.AddComponent<CraftingPanel>();
        craftingPanel.Setup(choicePanel, dialogueBox, recipeBook, config);
    }

    // เปลี่ยนภาพพื้นหลัง (ถ้าไม่มีภาพ ใช้สีพื้นแทน)
    void SetBackground(Sprite sprite)
    {
        UIBuilder.SetSprite(backgroundImage, sprite, UIColors.Background);
    }

    void UpdateTopBar()
    {
        int shownIndex = Mathf.Min(customerIndex + 1, config.customers.Count);
        customerCountText.text = "ลูกค้าคนที่ " + shownIndex + "/" + config.customers.Count;
        scoreText.text = "คะแนน: " + totalScore;
    }

    // ---------- ขั้นตอนของเกม ----------

    void StartGame()
    {
        customerIndex = 0;
        totalScore = 0;
        SetBackground(config.shopBackground);
        StartCustomer();
    }

    // ลูกค้าเข้าร้าน: สุ่มสถานการณ์ 1 แบบ แล้วเล่าปัญหา
    void StartCustomer()
    {
        currentCustomer = config.customers[customerIndex];
        int randomIndex = Random.Range(0, currentCustomer.situations.Count);
        currentSituation = currentCustomer.situations[randomIndex];

        UpdateTopBar();
        customerView.Show(currentCustomer, currentSituation);
        UIBuilder.ClearChildren(choicePanel);
        dialogueBox.ShowLines(currentSituation.introLines, ShowQuestions);
    }

    // ผู้เล่นเลือกคำถาม ถามได้หลายข้อ
    void ShowQuestions()
    {
        UIBuilder.ClearChildren(choicePanel);
        UIBuilder.CreateLabel(choicePanel, "อยากถามอะไรลูกค้าดี?", 32, 50);

        foreach (CustomerQuestion question in currentSituation.questions)
        {
            Button button = null;
            button = UIBuilder.CreateButton(choicePanel, question.question, UIColors.Question, 85, () =>
            {
                dialogueBox.ShowMessage(question.answer);
                button.image.color = UIColors.Asked; // เปลี่ยนสีให้รู้ว่าถามข้อนี้แล้ว
            });
        }

        UIBuilder.CreateButton(choicePanel, "พอแล้ว ไปปรุงยา >>", UIColors.Action, 70, OpenCrafting);
        dialogueBox.ShowMessage("ลองถามอาการเพิ่มเติม ก่อนตัดสินใจว่าจะปรุงยาอะไร");
    }

    void OpenCrafting()
    {
        craftingPanel.Open(DeliverPotion, ShowQuestions);
    }

    // ยื่นยาให้ลูกค้า: ถ้าตรงกับสถานการณ์ได้คะแนน
    void DeliverPotion(RecipeData brewed)
    {
        bool isCorrect = brewed == currentSituation.correctRecipe;
        if (isCorrect)
        {
            totalScore += currentCustomer.scoreIfCorrect;
            UpdateTopBar();
        }

        customerView.ShowReaction(isCorrect);
        List<string> reaction = isCorrect ? currentSituation.correctPotionLines : currentSituation.wrongPotionLines;
        UIBuilder.ClearChildren(choicePanel);
        dialogueBox.ShowLines(reaction, () => ShowCustomerResult(isCorrect));
    }

    void ShowCustomerResult(bool isCorrect)
    {
        UIBuilder.ClearChildren(choicePanel);

        if (isCorrect)
            UIBuilder.CreateLabel(choicePanel, "ยาถูกต้อง! ได้ +" + currentCustomer.scoreIfCorrect + " คะแนน", 36, 70);
        else
            UIBuilder.CreateLabel(choicePanel, "ยาไม่ตรงกับอาการ รอบนี้ไม่ได้คะแนน", 34, 70);

        UIBuilder.CreateLabel(choicePanel, "ยาที่ลูกค้าต้องการคือ " + currentSituation.correctRecipe.potionName, 28, 60);

        bool isLastCustomer = customerIndex == config.customers.Count - 1;
        UIBuilder.CreateButton(choicePanel, isLastCustomer ? "ปิดร้าน >>" : "ลูกค้าคนถัดไป >>", UIColors.Action, 70, NextCustomer);
        dialogueBox.ShowMessage(currentCustomer.customerName + "เดินออกจากร้านไปแล้ว");
    }

    void NextCustomer()
    {
        customerIndex++;
        if (customerIndex < config.customers.Count)
            StartCustomer();
        else
            ShowEnding();
    }

    // ---------- ฉากจบ ----------

    void ShowEnding()
    {
        bool passed = totalScore >= config.passScore;

        customerView.Hide();
        SetBackground(passed ? config.goodEndingImage : config.badEndingImage);
        UIBuilder.ClearChildren(choicePanel);
        UIBuilder.CreateLabel(choicePanel, passed ? config.goodEndingTitle : config.badEndingTitle, 44, 90);

        List<string> endingLines = passed ? config.goodEndingLines : config.badEndingLines;
        dialogueBox.ShowLines(endingLines, ShowEndingSummary);
    }

    void ShowEndingSummary()
    {
        UIBuilder.CreateLabel(choicePanel, "คะแนนรวม " + totalScore + " / " + GetMaxScore(), 34, 60);
        UIBuilder.CreateLabel(choicePanel, "เกณฑ์ผ่าน " + config.passScore + " คะแนน", 28, 50);
        UIBuilder.CreateButton(choicePanel, "เล่นใหม่", UIColors.Action, 70, StartGame);
        dialogueBox.ShowMessage("ขอบคุณที่เล่นนะ");
    }

    int GetMaxScore()
    {
        int max = 0;
        foreach (CustomerData customer in config.customers)
        {
            max += customer.scoreIfCorrect;
        }
        return max;
    }
}
