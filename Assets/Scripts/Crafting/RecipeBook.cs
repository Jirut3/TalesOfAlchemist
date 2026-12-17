using UnityEngine;
using UnityEngine.UI;

// ตำรายา: หน้าต่างที่เปิดทับหน้าจอ บอกว่าวัตถุดิบไหนรวมกันได้ยาอะไร และยาช่วยอะไร
// เปิดจากปุ่ม "ตำรายา" ตอนเลือกวัตถุดิบ ปิดด้วยปุ่ม X หรือคลิกพื้นที่มืดรอบ ๆ
public class RecipeBook : MonoBehaviour
{
    GameObject root;

    public void Build(Transform canvas, GameConfig config)
    {
        // พื้นมืดเต็มจอ คลิกแล้วปิดตำรา
        Button dim = UIBuilder.CreateButton(canvas, "", UIColors.Dim, 0, Close);
        RectTransform dimRect = dim.GetComponent<RectTransform>();
        dimRect.anchorMin = Vector2.zero;
        dimRect.anchorMax = Vector2.one;
        dimRect.offsetMin = Vector2.zero;
        dimRect.offsetMax = Vector2.zero;
        root = dim.gameObject;
        root.name = "RecipeBook";

        // หน้ากระดาษ (รับการคลิกไว้ ไม่ให้ทะลุไปปิดตำรา)
        RectTransform page = UIBuilder.CreatePanel(root.transform, "Page", UIColors.Parchment, new Vector2(0.10f, 0.06f), new Vector2(0.90f, 0.94f));
        Image pageImage = page.GetComponent<Image>();
        UIBuilder.SetSprite(pageImage, config.recipeBookPage, UIColors.Parchment);
        pageImage.raycastTarget = true;

        RectTransform list = UIBuilder.CreateListPanel(page, "Recipes", Color.clear, new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.92f));

        Text title = UIBuilder.CreateLabel(list, "ตำรายา", 44, 70);
        title.color = UIColors.Ink;
        title.fontStyle = FontStyle.Bold;

        foreach (RecipeData recipe in config.recipes)
        {
            if (recipe != null) CreateRecipeRow(list, recipe);
        }

        CreateCloseButton(page, config.closeIcon);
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

    void CreateCloseButton(Transform page, Sprite closeIcon)
    {
        Button close = UIBuilder.CreateButton(page, closeIcon != null ? "" : "X", UIColors.Back, 0, Close);
        RectTransform rect = close.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);
        rect.sizeDelta = new Vector2(80, 80);
        rect.anchoredPosition = new Vector2(-25, -25);

        if (closeIcon != null)
        {
            close.image.sprite = closeIcon;
            close.image.color = Color.white;
            close.image.preserveAspect = true;
        }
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
