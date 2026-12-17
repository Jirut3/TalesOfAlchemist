using System.Collections.Generic;
using UnityEngine;

// ข้อมูลสูตรยา 1 สูตร
[CreateAssetMenu(fileName = "NewRecipe", menuName = "Tales of Alchemist/Recipe")]
public class RecipeData : ScriptableObject
{
    public string potionName;

    public Sprite potionIcon;

    // วัตถุดิบที่ต้องใช้ปรุงยานี้
    public List<IngredientData> ingredients = new List<IngredientData>();

    [TextArea(2, 5)]
    public string effectDescription;
}
