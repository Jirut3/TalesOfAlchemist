using UnityEngine;

// ข้อมูลวัตถุดิบ 1 ชนิด
[CreateAssetMenu(fileName = "NewIngredient", menuName = "Tales of Alchemist/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string ingredientName;

    public Sprite icon;

    // สีประจำวัตถุดิบ ใช้แสดงแทนภาพตอนยังไม่มีภาพจริง
    public Color color = Color.white;

    [TextArea(2, 5)]
    public string description;
}
