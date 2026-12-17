using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ควบคุมลำดับของเกม: คิวลูกค้า, คะแนนรวม, ตัดสินฉากจบ
// เมนูหลัก → ลูกค้าเข้าร้าน (สุ่มสถานการณ์) → เล่าปัญหา → ถามคำถาม → ปรุงยา → ยื่นยา → ลูกค้าคนถัดไป → ฉากจบ → เล่นอีกครั้ง / เมนูหลัก
public class GameManager : MonoBehaviour
{
    [Tooltip("ข้อมูลเกมทั้งหมด (ลูกค้า วัตถุดิบ สูตรยา เกณฑ์คะแนน)")]
    public GameConfig config;

    [Tooltip("ฟอนต์ภาษาไทย (.ttf) เว้นว่างได้ จะใช้ฟอนต์ไทยของ Windows แทน")]
    public Font thaiFont;

    // ระบบย่อย (สร้างตอนเริ่มเกม)
    MainMenu mainMenu;
    DialogueBox dialogueBox;
    CustomerView customerView;
    CraftingPanel craftingPanel;
    RecipeBook recipeBook;
    EndingScreen endingScreen;

    // UI ที่ GameManager ดูแลเอง
    Image backgroundImage;
    GameObject gameScreen; // ทุกอย่างของหน้าร้าน ยกเว้นกล่องบทพูด
    Text customerCountText;
    Text scoreText;
    RectTransform choicePanel;

    // สถานะของเกม
    int customerIndex;
    int totalScore;
    CustomerData currentCustomer;
    CustomerSituation currentSituation;
    List<CustomerResult> results = new List<CustomerResult>();

    void Start()
    {
        if (!IsConfigValid()) return;

        UIBuilder.font = thaiFont != null
            ? thaiFont
            : Font.CreateDynamicFontFromOSFont(new[] { "Leelawadee UI", "Tahoma" }, 32);
        UIBuilder.SetTheme(config);

        BuildUI();
        ShowMainMenu();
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

        // หน้าร้าน: แถบบน ลูกค้า แผงตัวเลือก
        RectTransform screen = UIBuilder.CreatePanel(canvas, "GameScreen", Color.clear, Vector2.zero, Vector2.one);
        gameScreen = screen.gameObject;

        // แถบบน: ชื่อร้าน | ลูกค้าคนที่ | (เหรียญ) คะแนน
        RectTransform topBar = UIBuilder.CreatePanel(screen, "TopBar", UIColors.Panel, new Vector2(0.01f, 0.915f), new Vector2(0.99f, 0.995f));
        UIBuilder.StylePanel(topBar.GetComponent<Image>());
        Text shopNameText = UIBuilder.CreateText(topBar, config.shopName, 34, UIColors.Highlight, TextAnchor.MiddleLeft);
        shopNameText.rectTransform.offsetMin = new Vector2(45, 6);
        UIBuilder.AddTextOutline(shopNameText);
        customerCountText = UIBuilder.CreateText(topBar, "", 30, Color.white, TextAnchor.MiddleCenter);
        UIBuilder.AddTextOutline(customerCountText);

        RectTransform scoreArea = UIBuilder.CreatePanel(topBar, "Score", Color.clear, new Vector2(0.78f, 0f), new Vector2(1f, 1f));
        RectTransform coinArea = UIBuilder.CreatePanel(scoreArea, "Coin", Color.clear, new Vector2(0.15f, 0.12f), new Vector2(0.35f, 0.88f));
        if (config.coinIcon != null) UIBuilder.CreateImage(coinArea, "CoinIcon", config.coinIcon, Color.white);
        scoreText = UIBuilder.CreateText(scoreArea, "", 34, Color.white, TextAnchor.MiddleRight);
        scoreText.rectTransform.offsetMax = new Vector2(-45, -6);
        UIBuilder.AddTextOutline(scoreText);

        customerView = gameObject.AddComponent<CustomerView>();
        customerView.Build(screen);

        choicePanel = UIBuilder.CreateListPanel(screen, "ChoicePanel", UIColors.Panel, new Vector2(0.45f, 0.33f), new Vector2(0.97f, 0.90f));
        UIBuilder.StylePanel(choicePanel.GetComponent<Image>());
        choicePanel.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(36, 36, 28, 28);

        // ระบบอื่น ๆ (สร้างตามลำดับที่ต้องวาดทับกัน: อันหลังอยู่บนสุด)
        endingScreen = gameObject.AddComponent<EndingScreen>();
        endingScreen.Build(canvas, config, StartGame, ShowMainMenu);

        dialogueBox = gameObject.AddComponent<DialogueBox>();
        dialogueBox.Build(canvas);

        mainMenu = gameObject.AddComponent<MainMenu>();
        mainMenu.Build(canvas, config, StartGame);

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
        scoreText.text = totalScore + " คะแนน";
    }

    // ---------- เมนูหลัก ----------

    void ShowMainMenu()
    {
        gameScreen.SetActive(false);
        endingScreen.Hide();
        dialogueBox.SetVisible(false);
        SetBackground(config.menuBackground);
        mainMenu.Show();
    }

    // ---------- ขั้นตอนของเกม ----------

    void StartGame()
    {
        mainMenu.Hide();
        endingScreen.Hide();
        gameScreen.SetActive(true);
        dialogueBox.SetVisible(true);
        SetBackground(config.shopBackground);

        customerIndex = 0;
        totalScore = 0;
        results.Clear();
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
        dialogueBox.ShowLines(currentSituation.introLines, ShowQuestions, currentCustomer.customerName);
    }

    // ผู้เล่นเลือกคำถาม ถามได้หลายข้อ
    void ShowQuestions()
    {
        UIBuilder.ClearChildren(choicePanel);
        Text title = UIBuilder.CreateLabel(choicePanel, "อยากถามอะไรลูกค้าดี?", 32, 50);
        title.color = UIColors.Highlight;

        foreach (CustomerQuestion question in currentSituation.questions)
        {
            Button button = null;
            button = UIBuilder.CreateThemedButton(choicePanel, question.question, false, 85, () =>
            {
                dialogueBox.ShowMessage(question.answer, currentCustomer.customerName);
                // ทำให้ปุ่มจางลง ให้รู้ว่าถามข้อนี้แล้ว (ยังกดซ้ำได้)
                button.image.color = UIColors.Asked;
                button.GetComponentInChildren<Text>().color = new Color(0.8f, 0.8f, 0.8f);
            });
            button.GetComponentInChildren<Text>().fontSize = 28;
        }

        UIBuilder.CreateThemedButton(choicePanel, "พอแล้ว ไปปรุงยา >>", true, 70, OpenCrafting);
        dialogueBox.ShowMessage("ลองถามอาการเพิ่มเติม ก่อนตัดสินใจว่าจะปรุงยาอะไรนะ", config.guideName);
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

        // จดผลไว้สรุปตอนฉากจบ
        CustomerResult result = new CustomerResult();
        result.customer = currentCustomer;
        result.situation = currentSituation;
        result.givenPotion = brewed;
        result.isCorrect = isCorrect;
        results.Add(result);

        customerView.ShowReaction(isCorrect);
        List<string> reaction = isCorrect ? currentSituation.correctPotionLines : currentSituation.wrongPotionLines;
        UIBuilder.ClearChildren(choicePanel);
        dialogueBox.ShowLines(reaction, () => ShowCustomerResult(isCorrect), currentCustomer.customerName);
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
        UIBuilder.CreateThemedButton(choicePanel, isLastCustomer ? "ปิดร้าน >>" : "ลูกค้าคนถัดไป >>", true, 70, NextCustomer);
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

    // ภาพฉากจบเต็มจอ + ชื่อฉากจบ → บทบรรยาย → บทสรุปการตัดสินใจ
    void ShowEnding()
    {
        bool passed = totalScore >= config.passScore;
        EndingScreen.Unlock(passed);

        gameScreen.SetActive(false);
        SetBackground(passed ? config.goodEndingImage : config.badEndingImage);
        endingScreen.ShowTitle(passed);

        List<string> endingLines = passed ? config.goodEndingLines : config.badEndingLines;
        dialogueBox.ShowLines(endingLines, ShowEndingSummary);
    }

    void ShowEndingSummary()
    {
        dialogueBox.SetVisible(false);
        endingScreen.ShowSummary(results, totalScore, GetMaxScore());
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
