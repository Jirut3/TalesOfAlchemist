using System.Collections.Generic;
using UnityEngine;

// ข้อมูลรวมของเกมทั้งเกม ลากไฟล์นี้ไฟล์เดียวใส่ GameManager
[CreateAssetMenu(fileName = "GameConfig", menuName = "Tales of Alchemist/Game Config")]
public class GameConfig : ScriptableObject
{
    public string shopName = "ร้านยาจันทร์เสี้ยว";

    [Header("หน้าเมนูหลัก")]
    public string gameTitle = "Tales of Alchemist";
    public Sprite menuBackground;
    public Sprite titleRibbon;
    public string versionText = "Prototype v0.1";
    [TextArea(2, 5)] public string creditText = "พัฒนาโดย\nนาย จิรัฏฐ์ ผู้มีคุณ\n662110122";

    [Header("ธีม UI (ใช้ทั้งเกม เว้นว่างได้ จะใช้สีแทน)")]
    public Sprite menuButton;       // ปุ่มปกติ
    public Sprite buttonHover;      // ปุ่มตอนเอาเมาส์ชี้
    public Sprite buttonPressed;    // ปุ่มตอนกด
    public Sprite panelFrame;       // กรอบแผงต่าง ๆ (กล่องบทพูด แผงตัวเลือก)
    public Sprite scoreIcon;        // ไอคอนข้างคะแนน (ดาว)

    // ผู้ช่วยประจำร้านที่อธิบายวิธีเล่น
    public string guideName = "โกโก้";
    public Sprite guidePortrait;
    [TextArea(2, 4)]
    public List<string> howToPlayLines = new List<string>();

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
    public Sprite potBrewing;       // หม้อตอนกำลังปรุงยา

    [Header("เพลง (เฟดเข้า-ออก และวนเล่นเอง)")]
    [Range(0f, 1f)] public float musicVolume = 0.6f;
    public AudioClip menuMusic;
    public AudioClip happyEndingMusic;
    public AudioClip badEndingMusic;

    [Header("เสียงประกอบ")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public AudioClip clickSound;      // คลิกในเกม
    public AudioClip uiClickSound;    // คลิกปุ่มในหน้าเมนูหลัก
    [Range(0f, 4f)] public float uiClickBoost = 2.5f; // ไฟล์ SFX_UIClick เบา จึงขยายเสียงเฉพาะอันนี้ (1 = เท่าเดิม)
    public AudioClip doorBellSound;   // ลูกค้าเข้าร้าน
    public AudioClip selectSound;     // เลือกวัตถุดิบ
    public AudioClip brewingSound;    // กำลังปรุงยา
    public AudioClip successSound;    // ปรุงได้ยาจริง
    public AudioClip failSound;       // ได้ยาขุ่น (ไม่ตรงสูตร)
    public AudioClip deliverSound;    // ยื่นยาให้ลูกค้าดื่ม
    public AudioClip coinSound;       // ยาถูก ได้คะแนน
    public AudioClip wrongSound;      // ยาผิด ลูกค้าผิดหวัง
}
