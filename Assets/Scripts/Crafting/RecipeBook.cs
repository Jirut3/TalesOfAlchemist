using UnityEngine;
using UnityEngine.UI;

// ตำรายา: หน้าต่างที่เปิดทับหน้าจอ บอกว่าวัตถุดิบไหนรวมกันได้ยาอะไร และยาช่วยอะไร
// เปิดจากปุ่ม "ตำรายา" ตอนเลือกวัตถุดิบ ปิดด้วยปุ่ม X หรือคลิกพื้นที่มืดรอบ ๆ
public class RecipeBook : MonoBehaviour
{
    GameObject root;

    public void Build(Transform canvas, GameConfig config)
    {
        RectTransform page = UIBuilder.CreatePopup(canvas, "RecipeBook", config.recipeBookPage, new Vector2(0.10f, 0.06f), new Vector2(0.90f, 0.94f), Close);
        root = page.parent.gameObject;

        RectTransform list = UIBuilder.CreateListPanel(page, "Recipes", Color.clear, new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.92f));

        Text title = UIBuilder.CreateLabel(list, "ตำรายา", 44, 70);
        title.color = UIColors.Ink;
        title.fontStyle = FontStyle.Bold;

        foreach (RecipeData recipe in config.recipes)
        {
            if (recipe != null) CreateRecipeRow(list, recipe);
        }

        UIBuilder.CreateCloseButton(page, config.closeIcon, Close);
        Close();
    }

    // 1 แถว: [วัตถุดิบ] + [วัตถุดิบ] = [ยา]  ชื่อยา / สูตร / สรรพคุณ
    void CreateRecipeRow(Transform list, RecipeData recipe)
    {
        RectTransform row = UIBuilder.CreatePanel(list, recipe.potionName, UIColors.BookRow, Vector2.zero, Vector2.one);
        LayoutElement rowLayout = row.gameObject.AddComponent<LayoutElement>();
        rowLayout.minHeight = 140;
        rowLayout.preferredHeight = 140;

        HorizontalLayoutGroup layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(15, 15, 10, 10);
        layout.spacing = 8;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        string ingredientNames = "";
        for (int i = 0; i < recipe.ingredients.Count; i++)
        {
            IngredientData ingredient = recipe.ingredients[i];
            if (i > 0)
            {
                CreateSymbol(row, "+");
                ingredientNames += " + ";
            }
            UIBuilder.CreateLayoutImage(row, ingredient.icon, ingredient.color, 95, 95);
            ingredientNames += ingredient.ingredientName;
        }

        CreateSymbol(row, "=");
        UIBuilder.CreateLayoutImage(row, recipe.potionIcon, UIColors.Highlight, 110, 115);

        Text info = UIBuilder.CreateText(row, "", 26, UIColors.Ink, TextAnchor.MiddleLeft);
        info.text = "<b><size=30>" + recipe.potionName + "</size></b>\n"
                  + "สูตร: " + ingredientNames + "\n"
                  + "ช่วย: " + recipe.effectDescription;
        LayoutElement infoLayout = info.gameObject.AddComponent<LayoutElement>();
        infoLayout.flexibleWidth = 1;
        infoLayout.minHeight = 120;
    }

    void CreateSymbol(Transform row, string symbol)
    {
        Text text = UIBuilder.CreateText(row, symbol, 40, UIColors.Ink, TextAnchor.MiddleCenter);
        LayoutElement layout = text.gameObject.AddComponent<LayoutElement>();
        layout.minWidth = 36;
        layout.preferredWidth = 36;
    }

    public void Open()
    {
        root.SetActive(true);
    }

    public void Close()
    {
        root.SetActive(false);
    }
}
