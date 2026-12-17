using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Prototype วงจรการเล่น 1 รอบกับลูกค้า 1 คน
// ลูกค้าเล่าปัญหา → ผู้เล่นถามคำถาม → เลือกวัตถุดิบ → ปรุงยา → ส่งยา → ดูคะแนน → เล่นใหม่
// UI ทั้งหมดสร้างด้วยโค้ดตอนเริ่มเกม
public class ShopPrototype : MonoBehaviour
{
    [Header("ข้อมูลเกม")]
    public CustomerData customer;
    public List<IngredientData> ingredients = new List<IngredientData>();
    public int ingredientsToSelect = 2;

    [Header("หน้าตา")]
    [Tooltip("ฟอนต์ภาษาไทย (.ttf) เว้นว่างได้ จะใช้ฟอนต์ไทยของ Windows แทน")]
    public Font thaiFont;
    public Color customerColor = new Color(0.35f, 0.55f, 0.75f);

    // สีของ UI
    static readonly Color BackgroundColor = new Color(0.16f, 0.12f, 0.10f);
    static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.35f);
    static readonly Color DialogueColor = new Color(0.10f, 0.08f, 0.07f, 0.95f);
    static readonly Color QuestionColor = new Color(0.85f, 0.75f, 0.55f);
    static readonly Color AskedColor = new Color(0.55f, 0.50f, 0.42f);
    static readonly Color ActionColor = new Color(0.30f, 0.60f, 0.35f);
    static readonly Color BackColor = new Color(0.40f, 0.40f, 0.40f);

    // UI ที่ต้องเปลี่ยนค่าระหว่างเล่น
    Image customerImage;
    Text customerNameText;
    Text dialogueText;
    Text continueHintText;
    Text scoreText;
    RectTransform choicePanel;

    // บทพูดที่กำลังแสดงทีละบรรทัด
    List<string> currentLines;
    int currentLineIndex;
    System.Action onLinesFinished;

    // ขั้นเลือกวัตถุดิบ
    List<IngredientData> selectedIngredients = new List<IngredientData>();
    Dictionary<IngredientData, Button> ingredientButtons = new Dictionary<IngredientData, Button>();
    Text craftingTitleText;
    Button brewButton;

    int score;
    bool potionIsCorrect;

    void Start()
    {
        if (customer == null || customer.correctRecipe == null || ingredients.Count == 0)
        {
            Debug.LogError("ShopPrototype: ใส่ Customer (ที่มี Correct Recipe) และ Ingredients ใน Inspector ก่อน");
            return;
        }

        if (thaiFont != null)
            UIBuilder.font = thaiFont;
        else
            UIBuilder.font = Font.CreateDynamicFontFromOSFont(new[] { "Leelawadee UI", "Tahoma" }, 32);

        CreateEventSystem();
        BuildUI();
        StartGame();
    }

    // ---------- สร้าง UI ----------

    // EventSystem ทำให้ปุ่มรับการคลิกได้ (ใช้ Input System แบบใหม่)
    void CreateEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;

        GameObject go = new GameObject("EventSystem", typeof(EventSystem));
        InputSystemUIInputModule inputModule = go.AddComponent<InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();
    }

    void BuildUI()
    {
        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Transform root = canvasObject.transform;
        UIBuilder.CreatePanel(root, "Background", BackgroundColor, Vector2.zero, Vector2.one);

        // แถบบน: ชื่อร้าน และคะแนน
        RectTransform topBar = UIBuilder.CreatePanel(root, "TopBar", PanelColor, new Vector2(0f, 0.92f), Vector2.one);
        UIBuilder.CreateText(topBar, "ร้านยาแห่งนักเล่นแร่แปรธาตุ", 36, Color.white, TextAnchor.MiddleLeft);
        scoreText = UIBuilder.CreateText(topBar, "", 36, Color.white, TextAnchor.MiddleRight);

        // ลูกค้า: สี่เหลี่ยมสีแทนรูป และชื่อ
        customerImage = UIBuilder.CreatePanel(root, "Customer", customerColor, new Vector2(0.10f, 0.45f), new Vector2(0.35f, 0.88f)).GetComponent<Image>();
        RectTransform nameArea = UIBuilder.CreatePanel(root, "CustomerName", Color.clear, new Vector2(0.03f, 0.36f), new Vector2(0.42f, 0.45f));
        customerNameText = UIBuilder.CreateText(nameArea, "", 32, Color.white, TextAnchor.MiddleCenter);

        // แผงด้านขวา: ปุ่มตัวเลือกต่าง ๆ เรียงจากบนลงล่าง
        choicePanel = UIBuilder.CreatePanel(root, "ChoicePanel", PanelColor, new Vector2(0.45f, 0.35f), new Vector2(0.97f, 0.90f));
        VerticalLayoutGroup layout = choicePanel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(20, 20, 20, 20);
        layout.spacing = 15;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        // กล่องบทพูดด้านล่าง: คลิกเพื่อไปบรรทัดถัดไป
        Button dialogueBox = UIBuilder.CreateButton(root, "", DialogueColor, 0, OnDialogueClicked);
        RectTransform dialogueRect = dialogueBox.GetComponent<RectTransform>();
        dialogueRect.anchorMin = new Vector2(0.03f, 0.04f);
        dialogueRect.anchorMax = new Vector2(0.97f, 0.32f);
        dialogueRect.offsetMin = Vector2.zero;
        dialogueRect.offsetMax = Vector2.zero;

        dialogueText = dialogueBox.GetComponentInChildren<Text>();
        dialogueText.fontSize = 34;
        dialogueText.alignment = TextAnchor.UpperLeft;
        dialogueText.supportRichText = true;
        dialogueText.rectTransform.offsetMin = new Vector2(40, 50);
        dialogueText.rectTransform.offsetMax = new Vector2(-40, -30);

        continueHintText = UIBuilder.CreateText(dialogueBox.transform, "คลิกเพื่อไปต่อ >>", 24, new Color(1f, 1f, 1f, 0.6f), TextAnchor.LowerRight);
    }

    // ลบปุ่มและข้อความเดิมในแผงด้านขวา
    void ClearChoicePanel()
    {
        foreach (Transform child in choicePanel)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = "คะแนน: " + score;
    }

    // ---------- ขั้นตอนของเกม ----------

    // 1. ลูกค้าเข้าร้านและเล่าปัญหา
    void StartGame()
    {
        score = 0;
        UpdateScoreText();

        customerNameText.text = customer.customerName;
        if (customer.portrait != null)
        {
            customerImage.sprite = customer.portrait;
            customerImage.color = Color.white;
        }

        ShowLines(customer.introLines, ShowQuestions);
    }

    // แสดงบทพูดทีละบรรทัด เมื่อครบทุกบรรทัดจะเรียก onFinished
    void ShowLines(List<string> lines, System.Action onFinished)
    {
        ClearChoicePanel();
        currentLines = lines;
        currentLineIndex = 0;
        onLinesFinished = onFinished;

        if (lines.Count == 0)
        {
            FinishLines();
            return;
        }

        dialogueText.text = lines[0];
        continueHintText.enabled = true;
    }

    void OnDialogueClicked()
    {
        if (currentLines == null) return; // ตอนนี้ไม่ได้แสดงบทพูดทีละบรรทัด

        currentLineIndex++;
        if (currentLineIndex < currentLines.Count)
            dialogueText.text = currentLines[currentLineIndex];
        else
            FinishLines();
    }

    void FinishLines()
    {
        currentLines = null;
        continueHintText.enabled = false;
        onLinesFinished();
    }

    // 2. ผู้เล่นเลือกคำถาม ถามได้หลายข้อ
    void ShowQuestions()
    {
        ClearChoicePanel();
        UIBuilder.CreateLabel(choicePanel, "เลือกคำถามที่จะถามลูกค้า", 32, 50);

        foreach (CustomerQuestion question in customer.questions)
        {
            Button button = null;
            button = UIBuilder.CreateButton(choicePanel, question.question, QuestionColor, 85, () =>
            {
                dialogueText.text = question.answer;
                button.image.color = AskedColor; // เปลี่ยนสีให้รู้ว่าถามข้อนี้แล้ว
            });
        }

        UIBuilder.CreateButton(choicePanel, "ไปปรุงยา >>", ActionColor, 70, ShowCrafting);
    }

    // 3. เลือกวัตถุดิบ
    void ShowCrafting()
    {
        ClearChoicePanel();
        selectedIngredients.Clear();
        ingredientButtons.Clear();

        craftingTitleText = UIBuilder.CreateLabel(choicePanel, "", 32, 50);

        foreach (IngredientData ingredient in ingredients)
        {
            if (ingredient == null) continue;

            Button button = UIBuilder.CreateButton(choicePanel, ingredient.ingredientName, ingredient.color, 75, () => ToggleIngredient(ingredient));

            // กรอบสีขาว แสดงเมื่อเลือกวัตถุดิบนี้
            Outline outline = button.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(6, 6);
            outline.enabled = false;

            ingredientButtons.Add(ingredient, button);
        }

        brewButton = UIBuilder.CreateButton(choicePanel, "ปรุงยา", ActionColor, 70, Brew);
        UIBuilder.CreateButton(choicePanel, "<< กลับไปถามลูกค้า", BackColor, 70, ShowQuestions);

        dialogueText.text = "เลือกวัตถุดิบ " + ingredientsToSelect + " ชนิดที่คิดว่าช่วยลูกค้าได้ (กดซ้ำเพื่อยกเลิก)";
        RefreshCraftingUI();
    }

    void ToggleIngredient(IngredientData ingredient)
    {
        if (selectedIngredients.Contains(ingredient))
        {
            selectedIngredients.Remove(ingredient);
        }
        else if (selectedIngredients.Count >= ingredientsToSelect)
        {
            dialogueText.text = "เลือกได้แค่ " + ingredientsToSelect + " ชนิด กดวัตถุดิบที่เลือกไว้เพื่อยกเลิกก่อน";
            return;
        }
        else
        {
            selectedIngredients.Add(ingredient);
        }

        // แสดงคุณสมบัติของวัตถุดิบที่เพิ่งกด
        dialogueText.text = "<b>" + ingredient.ingredientName + "</b>: " + ingredient.description;
        RefreshCraftingUI();
    }

    // อัปเดตหัวข้อ กรอบที่เลือก และปุ่มปรุงยา
    void RefreshCraftingUI()
    {
        craftingTitleText.text = "เลือกวัตถุดิบ (" + selectedIngredients.Count + "/" + ingredientsToSelect + ")";

        foreach (KeyValuePair<IngredientData, Button> pair in ingredientButtons)
        {
            bool isSelected = selectedIngredients.Contains(pair.Key);
            pair.Value.GetComponent<Outline>().enabled = isSelected;
            pair.Value.GetComponentInChildren<Text>().text = isSelected
                ? pair.Key.ingredientName + "  (เลือกแล้ว)"
                : pair.Key.ingredientName;
        }

        brewButton.interactable = selectedIngredients.Count == ingredientsToSelect;
    }

    // 4. ปรุงยา: ตรวจว่าวัตถุดิบตรงกับสูตรไหม (ลำดับไม่สำคัญ)
    void Brew()
    {
        RecipeData recipe = customer.correctRecipe;
        potionIsCorrect = HasSameIngredients(selectedIngredients, recipe.ingredients);

        ClearChoicePanel();
        UIBuilder.CreateLabel(choicePanel, "ปรุงยาเสร็จแล้ว!", 36, 60);

        if (potionIsCorrect)
        {
            UIBuilder.CreateLabel(choicePanel, "ได้ " + recipe.potionName, 32, 60);
            UIBuilder.CreateLabel(choicePanel, recipe.effectDescription, 26, 100);
        }
        else
        {
            UIBuilder.CreateLabel(choicePanel, "ได้ยาปริศนา (ไม่ตรงกับสูตรใด)", 32, 60);
        }

        UIBuilder.CreateButton(choicePanel, "ส่งยาให้ลูกค้า", ActionColor, 70, DeliverPotion);
        dialogueText.text = "ยาพร้อมแล้ว ส่งให้ " + customer.customerName + " ได้เลย";
    }

    // วัตถุดิบสองชุดเหมือนกันไหม โดยไม่สนลำดับ
    bool HasSameIngredients(List<IngredientData> selected, List<IngredientData> required)
    {
        if (selected.Count != required.Count) return false;

        foreach (IngredientData ingredient in required)
        {
            if (!selected.Contains(ingredient)) return false;
        }
        return true;
    }

    // 5. ส่งยา: ลูกค้าพูดตามผลลัพธ์ แล้วสรุปคะแนน
    void DeliverPotion()
    {
        if (potionIsCorrect)
        {
            score += customer.scoreIfCorrect;
            UpdateScoreText();
            ShowLines(customer.correctPotionLines, ShowResult);
        }
        else
        {
            ShowLines(customer.wrongPotionLines, ShowResult);
        }
    }

    // 6. สรุปผล และปุ่มเล่นใหม่
    void ShowResult()
    {
        ClearChoicePanel();

        if (potionIsCorrect)
            UIBuilder.CreateLabel(choicePanel, "ยาถูกต้อง! ได้ +" + customer.scoreIfCorrect + " คะแนน", 36, 70);
        else
            UIBuilder.CreateLabel(choicePanel, "ยาไม่ถูกต้อง ไม่ได้คะแนน", 36, 70);

        UIBuilder.CreateLabel(choicePanel, "คะแนนรวม: " + score, 32, 60);
        UIBuilder.CreateButton(choicePanel, "เล่นใหม่", ActionColor, 70, StartGame);
    }
}
