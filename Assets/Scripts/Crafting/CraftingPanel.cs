using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// หน้าเลือกวัตถุดิบและปรุงยา
// เมื่อผู้เล่นกด "ยื่นยาให้ลูกค้า" จะส่งยาที่ปรุงได้กลับไปให้ GameManager (null = ไม่ตรงสูตรไหนเลย)
public class CraftingPanel : MonoBehaviour
{
    // ขนาดช่องวัตถุดิบ (3 คอลัมน์ 2 แถว พอดีกับวัตถุดิบ 6 ชนิด)
    const int Columns = 3;
    const float CellWidth = 300;
    const float CellHeight = 185;
    const float SlotSize = 145;
    const float Gap = 12;

    // เวลาที่หม้อเดือดก่อนได้ยา (วินาที)
    const float BrewDuration = 2f;

    // ช่องวัตถุดิบ 1 ช่อง: กรอบ และชื่อ
    class IngredientSlot
    {
        public Image frame;
        public Outline outline;
        public Text nameText;
    }

    RectTransform panel;
    DialogueBox dialogueBox;
    RecipeBook recipeBook;
    AudioManager audioManager;
    GameConfig config;

    Action<RecipeData> onPotionReady;
    Action onBack;

    List<IngredientData> selectedIngredients = new List<IngredientData>();
    Dictionary<IngredientData, IngredientSlot> slots = new Dictionary<IngredientData, IngredientSlot>();
    Text titleText;
    Button brewButton;

    public void Setup(RectTransform choicePanel, DialogueBox dialogue, RecipeBook book, AudioManager audio, GameConfig gameConfig)
    {
        panel = choicePanel;
        dialogueBox = dialogue;
        recipeBook = book;
        audioManager = audio;
        config = gameConfig;
    }

    // เปิดหน้าเลือกวัตถุดิบ
    public void Open(Action<RecipeData> whenPotionReady, Action whenBack)
    {
        onPotionReady = whenPotionReady;
        onBack = whenBack;

        UIBuilder.ClearChildren(panel);
        selectedIngredients.Clear();
        slots.Clear();

        titleText = UIBuilder.CreateLabel(panel, "", 32, 50);

        Transform grid = CreateIngredientGrid(config.ingredients.Count);
        foreach (IngredientData ingredient in config.ingredients)
        {
            if (ingredient != null) slots.Add(ingredient, CreateIngredientSlot(grid, ingredient));
        }

        // ปุ่มด้านล่าง: ปรุงยา / ตำรายา / กลับ
        RectTransform buttons = UIBuilder.CreateRow(panel, 65);
        brewButton = UIBuilder.CreateThemedButton(buttons, "ปรุงยา!", true, 65, () => StartCoroutine(Brew()));
        UIBuilder.MuteClickSound(brewButton); // ใช้เสียงปรุงยาแทน
        UIBuilder.CreateThemedButton(buttons, "เปิดตำรายา", false, 65, recipeBook.Open);
        UIBuilder.CreateThemedButton(buttons, "<< กลับไปถาม", false, 65, () => onBack());

        dialogueBox.ShowMessage("เลือกวัตถุดิบ " + config.ingredientsPerPotion + " อย่างที่น่าจะช่วยได้ กดซ้ำเพื่อเอาออก ถ้าจำสูตรไม่ได้ เปิดตำรายาดูได้นะ", config.guideName);
        RefreshUI();
    }

    // ตารางช่องวัตถุดิบ
    Transform CreateIngredientGrid(int ingredientCount)
    {
        GameObject gridObject = new GameObject("IngredientGrid", typeof(RectTransform), typeof(GridLayoutGroup), typeof(LayoutElement));
        gridObject.transform.SetParent(panel, false);

        GridLayoutGroup grid = gridObject.GetComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Columns;
        grid.cellSize = new Vector2(CellWidth, CellHeight);
        grid.spacing = new Vector2(Gap, Gap);
        grid.childAlignment = TextAnchor.UpperCenter;

        int rows = (ingredientCount + Columns - 1) / Columns;
        float height = rows * CellHeight + (rows - 1) * Gap;
        LayoutElement layout = gridObject.GetComponent<LayoutElement>();
        layout.minHeight = height;
        layout.preferredHeight = height;

        return gridObject.transform;
    }

    // ช่องวัตถุดิบ: กรอบ + รูปวัตถุดิบ (กดได้) และชื่อด้านล่าง
    IngredientSlot CreateIngredientSlot(Transform grid, IngredientData ingredient)
    {
        GameObject cell = new GameObject(ingredient.name, typeof(RectTransform));
        cell.transform.SetParent(grid, false);

        Button button = UIBuilder.CreateButton(cell.transform, "", UIColors.Slot, 0, () => ToggleIngredient(ingredient));
        UIBuilder.MuteClickSound(button); // ใช้เสียงเลือกวัตถุดิบแทน
        RectTransform buttonRect = button.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 1);
        buttonRect.anchorMax = new Vector2(0.5f, 1);
        buttonRect.pivot = new Vector2(0.5f, 1);
        buttonRect.sizeDelta = new Vector2(SlotSize, SlotSize);
        buttonRect.anchoredPosition = Vector2.zero;

        IngredientSlot slot = new IngredientSlot();
        slot.frame = button.image;
        slot.frame.preserveAspect = true;
        UIBuilder.SetSprite(slot.frame, config.ingredientSlot, UIColors.Slot);

        // รูปวัตถุดิบอยู่ด้านในกรอบ
        Image icon = UIBuilder.CreateImage(button.transform, "Icon", ingredient.icon, ingredient.color);
        icon.rectTransform.offsetMin = new Vector2(24, 24);
        icon.rectTransform.offsetMax = new Vector2(-24, -24);

        // กรอบเรืองแสงแบบง่าย ใช้เมื่อไม่มีรูปกรอบตอนเลือก
        slot.outline = button.gameObject.AddComponent<Outline>();
        slot.outline.effectColor = UIColors.Highlight;
        slot.outline.effectDistance = new Vector2(6, 6);
        slot.outline.enabled = false;

        slot.nameText = UIBuilder.CreateText(cell.transform, ingredient.ingredientName, 26, Color.white, TextAnchor.LowerCenter);
        slot.nameText.rectTransform.offsetMin = new Vector2(0, 0);
        slot.nameText.rectTransform.offsetMax = new Vector2(0, 0);
        UIBuilder.AddTextOutline(slot.nameText);

        return slot;
    }

    void ToggleIngredient(IngredientData ingredient)
    {
        if (selectedIngredients.Contains(ingredient))
        {
            selectedIngredients.Remove(ingredient);
        }
        else if (selectedIngredients.Count >= config.ingredientsPerPotion)
        {
            dialogueBox.ShowMessage("ใส่ได้แค่ " + config.ingredientsPerPotion + " อย่างนะ ถ้าจะเปลี่ยน กดอันที่เลือกไว้เพื่อเอาออกก่อน", config.guideName);
            return;
        }
        else
        {
            selectedIngredients.Add(ingredient);
        }

        audioManager.PlaySfx(config.selectSound);

        // แสดงคุณสมบัติของวัตถุดิบที่เพิ่งกด
        dialogueBox.ShowMessage("<b>" + ingredient.ingredientName + "</b>: " + ingredient.description);
        RefreshUI();
    }

    // อัปเดตหัวข้อ กรอบที่เลือก และปุ่มปรุงยา
    void RefreshUI()
    {
        titleText.text = "เลือกวัตถุดิบ (" + selectedIngredients.Count + "/" + config.ingredientsPerPotion + ")";

        foreach (KeyValuePair<IngredientData, IngredientSlot> pair in slots)
        {
            bool isSelected = selectedIngredients.Contains(pair.Key);
            IngredientSlot slot = pair.Value;

            if (config.ingredientSlotSelected != null)
                UIBuilder.SetSprite(slot.frame, isSelected ? config.ingredientSlotSelected : config.ingredientSlot, UIColors.Slot);
            else
                slot.outline.enabled = isSelected;

            slot.nameText.color = isSelected ? UIColors.Highlight : Color.white;
            slot.nameText.fontStyle = isSelected ? FontStyle.Bold : FontStyle.Normal;
        }

        brewButton.interactable = selectedIngredients.Count == config.ingredientsPerPotion;

        // ปุ่มที่ยังกดไม่ได้ ให้ตัวหนังสือจางลง
        Text brewText = brewButton.GetComponentInChildren<Text>();
        Color textColor = brewText.color;
        textColor.a = brewButton.interactable ? 1f : 0.4f;
        brewText.color = textColor;
    }

    // ปรุงยา: หาว่าวัตถุดิบที่เลือกตรงกับสูตรไหน แล้วแสดงยาที่ได้
    // ปรุงยา: หม้อเดือด (เสียงปรุงยา) → ได้ยา (เสียงสำเร็จ หรือเสียงล้มเหลวถ้าได้ยาขุ่น)
    IEnumerator Brew()
    {
        RecipeData brewed = FindRecipe(selectedIngredients);

        UIBuilder.ClearChildren(panel);
        UIBuilder.CreateLabel(panel, "กำลังปรุงยา...", 36, 50);
        if (config.potBrewing != null) UIBuilder.CreateLayoutImage(panel, config.potBrewing, Color.white, 260, 260);
        dialogueBox.ShowMessage("ปุด ๆ ๆ ... รอหม้อเดือดสักครู่นะ", config.guideName);

        audioManager.PlayBrewing();
        yield return new WaitForSeconds(BrewDuration);
        audioManager.StopBrewing();
        audioManager.PlaySfx(brewed != null ? config.successSound : config.failSound);

        UIBuilder.ClearChildren(panel);
        UIBuilder.CreateLabel(panel, "ปรุงเสร็จแล้ว!", 36, 50);

        Sprite potionSprite = brewed != null ? brewed.potionIcon : config.failedPotionIcon;
        if (potionSprite != null) UIBuilder.CreateLayoutImage(panel, potionSprite, Color.white, 170, 170);

        if (brewed != null)
        {
            UIBuilder.CreateLabel(panel, "ได้ " + brewed.potionName, 32, 50);
            UIBuilder.CreateLabel(panel, brewed.effectDescription, 26, 70);
        }
        else
        {
            UIBuilder.CreateLabel(panel, "ยาออกมาเป็นสีขุ่น ๆ ดูไม่ตรงสูตรไหนเลย", 30, 70);
        }

        Button deliverButton = UIBuilder.CreateThemedButton(panel, "ยื่นยาให้ลูกค้า", true, 70, () => onPotionReady(brewed));
        UIBuilder.MuteClickSound(deliverButton); // GameManager เล่นเสียงยื่นยาแทน
        dialogueBox.ShowMessage("ยาพร้อมแล้ว ยื่นให้ลูกค้าได้เลย", config.guideName);
    }

    // หาสูตรที่ใช้วัตถุดิบตรงกับที่เลือก (ลำดับไม่สำคัญ) ถ้าไม่มีคืนค่า null
    RecipeData FindRecipe(List<IngredientData> chosen)
    {
        foreach (RecipeData recipe in config.recipes)
        {
            if (HasSameIngredients(chosen, recipe.ingredients)) return recipe;
        }
        return null;
    }

    bool HasSameIngredients(List<IngredientData> chosen, List<IngredientData> required)
    {
        if (chosen.Count != required.Count) return false;

        foreach (IngredientData ingredient in required)
        {
            if (!chosen.Contains(ingredient)) return false;
        }
        return true;
    }
}
