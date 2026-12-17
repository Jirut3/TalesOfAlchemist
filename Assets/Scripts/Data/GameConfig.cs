using System.Collections.Generic;
using UnityEngine;

// ข้อมูลรวมของเกมทั้งเกม ลากไฟล์นี้ไฟล์เดียวใส่ GameManager
[CreateAssetMenu(fileName = "GameConfig", menuName = "Tales of Alchemist/Game Config")]
public class GameConfig : ScriptableObject
{
    public string shopName = "ร้านยาหม้อทองคำ";

    [Header("ลูกค้า (เข้าร้านตามลำดับในรายการ)")]
    public List<CustomerData> customers = new List<CustomerData>();

    [Header("วัตถุดิบที่มีในร้าน และสูตรยาทั้งหมด")]
    public List<IngredientData> ingredients = new List<IngredientData>();
    public List<RecipeData> recipes = new List<RecipeData>();
    public int ingredientsPerPotion = 2;

    [Header("ฉากจบ")]
    // คะแนนรวมถึงเท่านี้ได้ฉากจบดี
    public int passScore = 10;

    public string goodEndingTitle;
    [TextArea(2, 5)]
    public List<string> goodEndingLines = new List<string>();

    public string badEndingTitle;
    [TextArea(2, 5)]
    public List<string> badEndingLines = new List<string>();

    [Header("ภาพประกอบ (เว้นว่างได้ จะใช้สีแทน)")]
    public Sprite shopBackground;
    public Sprite goodEndingImage;
    public Sprite badEndingImage;
    public Sprite ingredientSlot;
    public Sprite ingredientSlotSelected;
    public Sprite failedPotionIcon;
    public Sprite recipeBookPage;
    public Sprite closeIcon;
}
