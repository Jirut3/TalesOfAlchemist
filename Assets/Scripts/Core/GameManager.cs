using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ควบคุมลำดับของเกม: คิวลูกค้า, คะแนนรวม, ตัดสินฉากจบ
// เมนูหลัก → ลูกค้าเข้าร้าน (สุ่มสถานการณ์) → เล่าปัญหา → ถามคำถาม → ปรุงยา → ยื่นยา → ลูกค้าคนถัดไป → ฉากจบ → เล่นอีกครั้ง / เมนูหลัก
// การเปลี่ยนหน้าจอใช้ Coroutine (IEnumerator) เพื่อรอเฟดภาพ/เสียงให้เสร็จก่อนทำขั้นต่อไป
public class GameManager : MonoBehaviour
{
    // เวลาของการเฟดและจังหวะต่าง ๆ (วินาที)
    const float ScreenFadeTime = 0.8f;
    const float CustomerFadeTime = 0.8f;
    const float DoorBellWait = 1.2f;   // หลังกระดิ่งดัง ก่อนลูกค้าปรากฏ
    const float DrinkWait = 1.5f;      // ลูกค้าดื่มยา ก่อนแสดงผล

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
    AudioManager audioManager;
    ScreenFader screenFader;

    // UI ที่ GameManager ดูแลเอง
    Image backgroundImage;
    GameObject gameScreen; // ทุกอย่างของหน้าร้าน ยกเว้นกล่องบทพูด
    Text customerCountText;
    Text scoreText;
    RectTransform scoreStar;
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

        audioManager = gameObject.AddComponent<AudioManager>();
        audioManager.Setup(config);

        BuildUI();
        OpenMainMenu(); // เปิดเกมแล้วเข้าหน้าเมนูทันที ไม่ต้องเฟด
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

        // แถบบน: ชื่อร้าน | ลูกค้าคนที่ | ดาว คะแนน
        RectTransform topBar = UIBuilder.CreatePanel(screen, "TopBar", UIColors.Panel, new Vector2(0.01f, 0.915f), new Vector2(0.99f, 0.995f));
        UIBuilder.StylePanel(topBar.GetComponent<Image>());
        Text shopNameText = UIBuilder.CreateText(topBar, config.shopName, 34, UIColors.Highlight, TextAnchor.MiddleLeft);
        shopNameText.rectTransform.offsetMin = new Vector2(45, 6);
        UIBuilder.AddTextOutline(shopNameText);
        customerCountText = UIBuilder.CreateText(topBar, "", 30, Color.white, TextAnchor.MiddleCenter);
        UIBuilder.AddTextOutline(customerCountText);

        // คะแนน: รูปดาวชิดหน้าตัวเลข (ดาวเด้งเมื่อได้คะแนน)
        RectTransform scoreArea = UIBuilder.CreatePanel(topBar, "Score", Color.clear, new Vector2(0.80f, 0f), new Vector2(0.98f, 1f));
        scoreStar = UIBuilder.CreatePanel(scoreArea, "Star", Color.clear, new Vector2(0.02f, 0.06f), new Vector2(0.24f, 0.94f));
        if (config.scoreIcon != null) UIBuilder.CreateImage(scoreStar, "StarIcon", config.scoreIcon, Color.white);
        scoreText = UIBuilder.CreateText(scoreArea, "", 34, Color.white, TextAnchor.MiddleLeft);
        scoreText.rectTransform.anchorMin = new Vector2(0.26f, 0f);
        scoreText.rectTransform.offsetMin = new Vector2(0, 8);
        scoreText.rectTransform.offsetMax = new Vector2(-10, -8);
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
        mainMenu.Build(canvas, config, audioManager, StartGame);

        // ตำรายาเปิดทับทุกอย่าง
        recipeBook = gameObject.AddComponent<RecipeBook>();
        recipeBook.Build(canvas, config);

        // ม่านเฟดจอดำ อยู่บนสุดจริง ๆ
        screenFader = gameObject.AddComponent<ScreenFader>();
        screenFader.Build(canvas);

        craftingPanel = gameObject.AddComponent<CraftingPanel>();
        craftingPanel.Setup(choicePanel, dialogueBox, recipeBook, audioManager, config);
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

    // ดาวข้างคะแนนขยายแล้วหดกลับ เมื่อได้คะแนน
    IEnumerator PopStar()
    {
        const float duration = 0.4f;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float scale = 1f + 0.5f * Mathf.Sin(t / duration * Mathf.PI);
            scoreStar.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        scoreStar.localScale = Vector3.one;
    }

    // ---------- เมนูหลัก ----------

    // กลับเมนูหลักจากฉากจบ: จอมืด → เปลี่ยนเป็นหน้าเมนู → จอสว่าง
    void ShowMainMenu()
    {
        StartCoroutine(ShowMainMenuRoutine());
    }

    IEnumerator ShowMainMenuRoutine()
    {
        yield return screenFader.FadeOut(ScreenFadeTime);
        OpenMainMenu();
        yield return screenFader.FadeIn(ScreenFadeTime);
    }

    // เปลี่ยนเป็นหน้าเมนู + เปิดเพลงเมนู (ตอนเปิดเกมเรียกตรง ๆ ไม่ต้องเฟด)
    void OpenMainMenu()
    {
        gameScreen.SetActive(false);
        endingScreen.Hide();
        dialogueBox.SetVisible(false);
        SetBackground(config.menuBackground);
        mainMenu.Show();
        audioManager.isInMenu = true;
        audioManager.PlayMusic(config.menuMusic); // เพลงฉากจบ (ถ้ามี) จะเฟดออกก่อน
    }

    // ---------- ขั้นตอนของเกม ----------

    void StartGame()
    {
        StartCoroutine(StartGameRoutine());
    }

    // ปิดเพลง + จอมืด → เข้าหน้าร้าน (ยังไม่มีลูกค้า) → จอสว่าง → ลูกค้าคนแรกเข้าร้าน
    IEnumerator StartGameRoutine()
    {
        audioManager.isInMenu = false;
        audioManager.StopMusic();
        yield return screenFader.FadeOut(ScreenFadeTime);

        mainMenu.Hide();
        endingScreen.Hide();
        gameScreen.SetActive(true);
        dialogueBox.SetVisible(true);
        dialogueBox.ShowMessage("");
        SetBackground(config.shopBackground);

        customerIndex = 0;
        totalScore = 0;
        results.Clear();
        UpdateTopBar();
        UIBuilder.ClearChildren(choicePanel);

        yield return screenFader.FadeIn(ScreenFadeTime);
        yield return CustomerEnters();
    }

    // ลูกค้าเข้าร้าน: กระดิ่งดัง → รอสักครู่ → ลูกค้าค่อย ๆ ปรากฏ → เล่าปัญหา
    // สุ่มสถานการณ์ของลูกค้า 1 แบบ
    IEnumerator CustomerEnters()
    {
        currentCustomer = config.customers[customerIndex];
        int randomIndex = Random.Range(0, currentCustomer.situations.Count);
        currentSituation = currentCustomer.situations[randomIndex];

        UpdateTopBar();
        UIBuilder.ClearChildren(choicePanel);
        dialogueBox.ShowMessage("<i>กริ๊ง~ เสียงกระดิ่งหน้าร้านดังขึ้น มีลูกค้าเข้ามาแล้ว</i>");
        audioManager.PlaySfx(config.doorBellSound);
        yield return new WaitForSeconds(DoorBellWait);

        customerView.Show(currentCustomer, currentSituation);
        yield return customerView.FadeIn(CustomerFadeTime);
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
            UIBuilder.SetFontSize(button.GetComponentInChildren<Text>(), 28);
        }

        UIBuilder.CreateThemedButton(choicePanel, "พอแล้ว ไปปรุงยา >>", true, 70, OpenCrafting);
        dialogueBox.ShowMessage("ลองถามอาการเพิ่มเติม ก่อนตัดสินใจว่าจะปรุงยาอะไรนะ", config.guideName);
    }

    void OpenCrafting()
    {
        craftingPanel.Open(DeliverPotion, ShowQuestions);
    }

    void DeliverPotion(RecipeData brewed)
    {
        StartCoroutine(DeliverPotionRoutine(brewed));
    }

    // ยื่นยาให้ลูกค้า: ลูกค้าดื่ม → ถ้าตรงกับสถานการณ์ได้คะแนน (เสียงเหรียญ) ถ้าผิดลูกค้าผิดหวัง
    IEnumerator DeliverPotionRoutine(RecipeData brewed)
    {
        UIBuilder.ClearChildren(choicePanel);
        audioManager.PlaySfx(config.deliverSound);
        dialogueBox.ShowMessage("<i>" + currentCustomer.customerName + "รับยาไปเปิดดื่ม...</i>");
        yield return new WaitForSeconds(DrinkWait);

        bool isCorrect = brewed == currentSituation.correctRecipe;
        if (isCorrect)
        {
            totalScore += currentCustomer.scoreIfCorrect;
            UpdateTopBar();
            audioManager.PlaySfx(config.coinSound);
            StartCoroutine(PopStar());
        }
        else
        {
            audioManager.PlaySfx(config.wrongSound);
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
        dialogueBox.ShowMessage("<i>" + currentCustomer.customerName + "โบกมือลา แล้วเดินออกจากร้านไป</i>");
    }

    void NextCustomer()
    {
        StartCoroutine(NextCustomerRoutine());
    }

    // ลูกค้าคนเดิมค่อย ๆ หายไป → คนถัดไปเข้าร้าน หรือไปฉากจบถ้าครบแล้ว
    IEnumerator NextCustomerRoutine()
    {
        UIBuilder.ClearChildren(choicePanel);
        yield return customerView.FadeOut(CustomerFadeTime);

        customerIndex++;
        if (customerIndex < config.customers.Count)
            yield return CustomerEnters();
        else
            yield return ShowEnding();
    }

    // ---------- ฉากจบ ----------

    // จอมืด → ภาพฉากจบเต็มจอ + ชื่อฉากจบ + เพลงฉากจบ → บทบรรยาย → บทสรุปการตัดสินใจ
    IEnumerator ShowEnding()
    {
        bool passed = totalScore >= config.passScore;
        EndingScreen.Unlock(passed);

        yield return screenFader.FadeOut(ScreenFadeTime);

        gameScreen.SetActive(false);
        SetBackground(passed ? config.goodEndingImage : config.badEndingImage);
        endingScreen.ShowTitle(passed);
        dialogueBox.ShowMessage("");
        audioManager.PlayMusic(passed ? config.happyEndingMusic : config.badEndingMusic);

        yield return screenFader.FadeIn(ScreenFadeTime);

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
