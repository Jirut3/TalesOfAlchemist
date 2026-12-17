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

// สถานการณ์ 1 แบบของลูกค้า: ปัญหาที่มาเล่า คำถาม ยาที่ถูก และบทพูดตอนได้ยา
// ลูกค้า 1 คนมีได้หลายสถานการณ์ เกมจะสุ่มมา 1 แบบทุกครั้งที่ลูกค้าเข้าร้าน
[System.Serializable]
public class CustomerSituation
{
    // ชื่อไว้ดูเองใน Inspector ไม่แสดงในเกม
    public string situationName;

    // รูปลูกค้าในสถานการณ์นี้ (เช่น ตัวแข็ง มีผ้าพันแผล) เว้นว่างได้ จะใช้รูปปกติของลูกค้าแทน
    public Sprite portrait;

    // บทพูดตอนเข้าร้านเล่าปัญหา (1 ช่อง = 1 บรรทัดที่แสดง)
    [TextArea(2, 5)]
    public List<string> introLines = new List<string>();

    // คำถามที่ผู้เล่นเลือกถามได้
    public List<CustomerQuestion> questions = new List<CustomerQuestion>();

    // ยาที่ถูกต้องสำหรับสถานการณ์นี้
    public RecipeData correctRecipe;

    // บทพูดเมื่อได้ยาถูก
    [TextArea(2, 5)]
    public List<string> correctPotionLines = new List<string>();

    // บทพูดเมื่อได้ยาผิด
    [TextArea(2, 5)]
    public List<string> wrongPotionLines = new List<string>();
}

// ข้อมูลลูกค้า 1 คน
[CreateAssetMenu(fileName = "NewCustomer", menuName = "Tales of Alchemist/Customer")]
public class CustomerData : ScriptableObject
{
    // ชื่อเรียกสั้น ๆ ใช้ในประโยค เช่น "ลีอา"
    public string customerName;

    // ฉายาหรืออาชีพ แสดงใต้ชื่อ เช่น "นายพรานจากเขาเหนือ"
    public string title;

    // รูปปกติ, รูปตอนดีใจ (ได้ยาถูก), รูปตอนผิดหวัง (ได้ยาผิด) เว้นว่างได้
    public Sprite portrait;
    public Sprite happyPortrait;
    public Sprite sadPortrait;

    // สีของสี่เหลี่ยมที่ใช้แทนรูป ตอนยังไม่มีภาพจริง
    public Color placeholderColor = new Color(0.35f, 0.55f, 0.75f);

    // คะแนนที่ได้เมื่อให้ยาถูก
    public int scoreIfCorrect = 10;

    // สถานการณ์ที่เป็นไปได้ เกมจะสุ่มมา 1 แบบ
    public List<CustomerSituation> situations = new List<CustomerSituation>();
}
