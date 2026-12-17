using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// สร้างข้อมูลตัวอย่าง (วัตถุดิบ สูตรยา ลูกค้า) ลง Assets/Data/ อัตโนมัติ
// ถ้ามีไฟล์ชื่อเดิมอยู่แล้ว จะเขียนทับข้อมูลในไฟล์นั้นแทนการสร้างซ้ำ
public static class SampleDataCreator
{
    const string IngredientFolder = "Assets/Data/Ingredients";
    const string RecipeFolder = "Assets/Data/Recipes";
    const string CustomerFolder = "Assets/Data/Customers";

    [MenuItem("Tools/Tales of Alchemist/Create Sample Data")]
    public static void CreateSampleData()
    {
        CreateFolder("Assets/Data", "Ingredients");
        CreateFolder("Assets/Data", "Recipes");
        CreateFolder("Assets/Data", "Customers");

        // ---------- วัตถุดิบ 4 ชนิด ----------
        // ตัวที่ถูกต้อง 2 ชนิด
        IngredientData fireRoot = CreateIngredient("Ing_FireRoot",
            "รากเพลิง",
            "รากไม้จากเชิงภูเขาไฟ ปลุกความร้อนจากภายในร่างกาย ไล่ความหนาวที่ไฟธรรมดาไม่อาจไล่ได้",
            new Color(0.9f, 0.35f, 0.15f));

        IngredientData dawnFlower = CreateIngredient("Ing_DawnFlower",
            "ดอกแสงอรุณ",
            "ดอกไม้ที่บานเฉพาะยามรุ่งสาง กลีบเก็บแสงแรกของวันไว้ ใช้ชำระล้างคำสาปและมนตร์ดำ",
            new Color(1f, 0.85f, 0.3f));

        // ตัวหลอก 2 ชนิด
        IngredientData moonHerb = CreateIngredient("Ing_MoonHerb",
            "หญ้าแสงจันทร์",
            "หญ้าที่เติบโตใต้แสงจันทร์เต็มดวง ช่วยให้จิตใจสงบและหลับสนิท",
            new Color(0.6f, 0.75f, 1f));

        IngredientData shadowShroom = CreateIngredient("Ing_ShadowShroom",
            "เห็ดเงา",
            "เห็ดจากถ้ำมืด ทำให้ร่างกายเย็นลงและชา นิยมใช้ลดไข้สูง",
            new Color(0.45f, 0.25f, 0.6f));

        // ---------- สูตรยา 1 สูตร ----------
        RecipeData frostCure = LoadOrCreate<RecipeData>(RecipeFolder + "/Rec_FrostCurseCure.asset");
        frostCure.potionName = "ยาสลายคำสาปเหมันต์";
        frostCure.ingredients = new List<IngredientData> { fireRoot, dawnFlower };
        frostCure.effectDescription = "คืนความอบอุ่นสู่ร่างกาย และสลายคำสาปน้ำแข็งที่เกาะกินผู้ถูกสาป";
        EditorUtility.SetDirty(frostCure);

        // ---------- ลูกค้า 1 คน ----------
        CustomerData lia = LoadOrCreate<CustomerData>(CustomerFolder + "/Cus_01_Lia.asset");
        lia.customerName = "ลีอา นักล่าแห่งเทือกเขาเหนือ";
        lia.introLines = new List<string>
        {
            "ท่านนักปรุงยา... ข้าเดินทางมาไกลจากเทือกเขาเหนือ",
            "มือทั้งสองข้างของข้าเย็นเฉียบราวกับก้อนน้ำแข็ง จนจับธนูไม่ได้มาหลายวันแล้ว",
            "ได้โปรดช่วยข้าด้วยเถิด"
        };
        lia.questions = new List<CustomerQuestion>
        {
            new CustomerQuestion
            {
                question = "อาการหนาวเป็นอย่างไร ผิงไฟแล้วดีขึ้นไหม?",
                answer = "ไม่เลย ต่อให้นั่งข้างกองไฟทั้งคืนก็ยังหนาว ความเย็นมันอยู่ข้างในตัวข้า ไม่ใช่ข้างนอก"
            },
            new CustomerQuestion
            {
                question = "ก่อนจะเป็นแบบนี้ ท่านไปเจออะไรมา?",
                answer = "ข้าแตะผลึกสีครามในถ้ำร้าง แล้วได้ยินเสียงกระซิบเป็นภาษาโบราณ... ยายของข้าเคยบอกว่าคำสาปทั้งหลายกลัวแสงแรกของวัน"
            },
            new CustomerQuestion
            {
                question = "ช่วงนี้นอนหลับได้ดีไหม?",
                answer = "หลับได้ตามปกติ เรื่องนอนไม่ใช่ปัญหาหรอก ข้าแค่อยากให้มือกลับมาอุ่นเหมือนเดิม"
            }
        };
        lia.correctRecipe = frostCure;
        lia.correctPotionLines = new List<string>
        {
            "ความอุ่นไหลกลับมาที่ปลายนิ้วแล้ว!",
            "ขอบคุณท่านมาก ข้าจะเล่าเรื่องร้านนี้ให้ทุกคนในหมู่บ้านฟัง"
        };
        lia.wrongPotionLines = new List<string>
        {
            "อืม... มือข้ายังเย็นเหมือนเดิม",
            "บางทีข้าอาจต้องไปหาความช่วยเหลือที่อื่นแล้วล่ะ"
        };
        lia.scoreIfCorrect = 10;
        EditorUtility.SetDirty(lia);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = lia;
        EditorGUIUtility.PingObject(lia);
        Debug.Log("สร้างข้อมูลตัวอย่างเรียบร้อย: วัตถุดิบ 4, สูตรยา 1, ลูกค้า 1");
    }

    static IngredientData CreateIngredient(string fileName, string displayName, string description, Color color)
    {
        IngredientData ingredient = LoadOrCreate<IngredientData>(IngredientFolder + "/" + fileName + ".asset");
        ingredient.ingredientName = displayName;
        ingredient.description = description;
        ingredient.color = color;
        EditorUtility.SetDirty(ingredient);
        return ingredient;
    }

    // โหลดไฟล์เดิมถ้ามี ถ้าไม่มีให้สร้างใหม่
    static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }

    static void CreateFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
