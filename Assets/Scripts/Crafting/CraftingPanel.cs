using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// หน้าเลือกวัตถุดิบและปรุงยา
// เมื่อผู้เล่นกด "ยื่นยาให้ลูกค้า" จะส่งยาที่ปรุงได้กลับไปให้ GameManager (null = ไม่ตรงสูตรไหนเลย)
public class CraftingPanel : MonoBehaviour
{
    RectTransform panel;
    DialogueBox dialogueBox;
    GameConfig config;

    Action<RecipeData> onPotionReady;
    Action onBack;

    List<IngredientData> selectedIngredients = new List<IngredientData>();
    Dictionary<IngredientData, Button> ingredientButtons = new Dictionary<IngredientData, Button>();
    Text titleText;
    Button brewButton;

    public void Setup(RectTransform choicePanel, DialogueBox dialogue, GameConfig gameConfig)
    {
        panel = choicePanel;
        dialogueBox = dialogue;
        config = gameConfig;
    }

    // เปิดหน้าเลือกวัตถุดิบ
    public void Open(Action<RecipeData> whenPotionReady, Action whenBack)
    {
        onPotionReady = whenPotionReady;
        onBack = whenBack;

        UIBuilder.ClearChildren(panel);
        selectedIngredients.Clear();
        ingredientButtons.Clear();

        titleText = UIBuilder.CreateLabel(panel, "", 32, 50);
        Transform grid = CreateIngredientGrid(config.ingredients.Count);

        foreach (IngredientData ingredient in config.ingredients)
        {
            if (ingredient == null) continue;

            Button button = UIBuilder.CreateButton(grid, ingredient.ingredientName, ingredient.color, 70, () => ToggleIngredient(ingredient));

            // กรอบสีขาว แสดงเมื่อเลือกวัตถุดิบนี้
            Outline outline = button.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(6, 6);
            outline.enabled = false;

            ingredientButtons.Add(ingredient, button);
        }

        brewButton = UIBuilder.CreateButton(panel, "ปรุงยา!", UIColors.Action, 65, Brew);
        UIBuilder.CreateButton(panel, "<< กลับไปคุยกับลูกค้า", UIColors.Back, 65, () => onBack());

        dialogueBox.ShowMessage("เลือกวัตถุดิบ " + config.ingredientsPerPotion + " อย่างที่น่าจะช่วยได้ กดซ้ำเพื่อเอาออก");
        RefreshUI();
    }

    // ตารางปุ่มวัตถุดิบ 2 คอลัมน์
    Transform CreateIngredientGrid(int ingredientCount)
    {
        const int columns = 2;
        const float cellHeight = 70;
        const float gap = 12;

        GameObject gridObject = new GameObject("IngredientGrid", typeof(RectTransform), typeof(GridLayoutGroup), typeof(LayoutElement));
        gridObject.transform.SetParent(panel, false);

        GridLayoutGroup grid = gridObject.GetComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.cellSize = new Vector2(465, cellHeight);
        grid.spacing = new Vector2(gap, gap);
        grid.childAlignment = TextAnchor.UpperCenter;

        int rows = (ingredientCount + columns - 1) / columns;
        float height = rows * cellHeight + (rows - 1) * gap;
        gridObject.GetComponent<LayoutElement>().preferredHeight = height;
        gridObject.GetComponent<LayoutElement>().minHeight = height;

        return gridObject.transform;
    }

    void ToggleIngredient(IngredientData ingredient)
    {
        if (selectedIngredients.Contains(ingredient))
        {
            selectedIngredients.Remove(ingredient);
        }
        else if (selectedIngredients.Count >= config.ingredientsPerPotion)
        {
            dialogueBox.ShowMessage("ใส่ได้แค่ " + config.ingredientsPerPotion + " อย่างนะ ถ้าจะเปลี่ยน กดอันที่เลือกไว้เพื่อเอาออกก่อน");
            return;
        }
        else
        {
            selectedIngredients.Add(ingredient);
        }

        // แสดงคุณสมบัติของวัตถุดิบที่เพิ่งกด
        dialogueBox.ShowMessage("<b>" + ingredient.ingredientName + "</b>: " + ingredient.description);
        RefreshUI();
    }

    // อัปเดตหัวข้อ กรอบที่เลือก และปุ่มปรุงยา
    void RefreshUI()
    {
        titleText.text = "เลือกวัตถุดิบ (" + selectedIngredients.Count + "/" + config.ingredientsPerPotion + ")";

        foreach (KeyValuePair<IngredientData, Button> pair in ingredientButtons)
        {
            bool isSelected = selectedIngredients.Contains(pair.Key);
            pair.Value.GetComponent<Outline>().enabled = isSelected;
            pair.Value.GetComponentInChildren<Text>().text = isSelected
                ? pair.Key.ingredientName + "  (เลือกแล้ว)"
                : pair.Key.ingredientName;
        }

        brewButton.interactable = selectedIngredients.Count == config.ingredientsPerPotion;
    }

    // ปรุงยา: หาว่าวัตถุดิบที่เลือกตรงกับสูตรไหน แล้วแสดงยาที่ได้
    void Brew()
    {
        RecipeData brewed = FindRecipe(selectedIngredients);

        UIBuilder.ClearChildren(panel);
        UIBuilder.CreateLabel(panel, "ปรุงเสร็จแล้ว!", 36, 60);

        if (brewed != null)
        {
            UIBuilder.CreateLabel(panel, "ได้ " + brewed.potionName, 32, 60);
            UIBuilder.CreateLabel(panel, brewed.effectDescription, 26, 100);
        }
        else
        {
            UIBuilder.CreateLabel(panel, "ยาออกมาเป็นสีขุ่น ๆ ดูไม่ตรงสูตรไหนเลย", 30, 100);
        }

        UIBuilder.CreateButton(panel, "ยื่นยาให้ลูกค้า", UIColors.Action, 70, () => onPotionReady(brewed));
        dialogueBox.ShowMessage("ยาพร้อมแล้ว ยื่นให้ลูกค้าได้เลย");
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
