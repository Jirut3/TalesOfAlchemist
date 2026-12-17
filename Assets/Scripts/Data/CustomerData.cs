using System.Collections.Generic;
using UnityEngine;

// คำถาม 1 ข้อที่ผู้เล่นเลือกถามลูกค้าได้ พร้อมคำตอบของลูกค้า
[System.Serializable]
public class CustomerQuestion
{
    [TextArea(1, 3)]
    public string question;

    [TextArea(2, 5)]
    public string answer;
}

// ข้อมูลลูกค้า 1 คน
[CreateAssetMenu(fileName = "NewCustomer", menuName = "Tales of Alchemist/Customer")]
public class CustomerData : ScriptableObject
{
    public string customerName;

    public Sprite portrait;

    // บทพูดตอนเข้าร้านเล่าปัญหา (1 ช่อง = 1 บรรทัดที่แสดง)
    [TextArea(2, 5)]
    public List<string> introLines = new List<string>();

    // คำถามที่ผู้เล่นเลือกถามได้
    public List<CustomerQuestion> questions = new List<CustomerQuestion>();

    // ยาที่ถูกต้องสำหรับลูกค้าคนนี้
    public RecipeData correctRecipe;

    // บทพูดเมื่อได้ยาถูก
    [TextArea(2, 5)]
    public List<string> correctPotionLines = new List<string>();

    // บทพูดเมื่อได้ยาผิด
    [TextArea(2, 5)]
    public List<string> wrongPotionLines = new List<string>();

    // คะแนนที่ได้เมื่อให้ยาถูก
    public int scoreIfCorrect = 10;
}
