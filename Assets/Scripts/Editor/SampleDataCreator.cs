using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// สร้างข้อมูลตัวอย่างของ Prototype ลง Assets/Data/ อัตโนมัติ
// วัตถุดิบ 6 ชนิด, สูตรยา 4 สูตร, ลูกค้า 2 คน (คนละ 2 สถานการณ์), GameConfig 1 ไฟล์
// ถ้ามีไฟล์ชื่อเดิมอยู่แล้ว จะเขียนทับข้อมูลในไฟล์นั้นแทนการสร้างซ้ำ
public static class SampleDataCreator
{
    const string IngredientFolder = "Assets/Data/Ingredients";
    const string RecipeFolder = "Assets/Data/Recipes";
    const string CustomerFolder = "Assets/Data/Customers";
    const string ConfigPath = "Assets/Data/GameConfig.asset";

    // ภาพที่ตัดแล้ว (จาก Tools/ArtCutter) และภาพเต็มจอ
    const string SpriteFolder = "Assets/Art/Sprites/";
    const string ArtFolder = "Assets/Art/ArtStyle/";

    [MenuItem("Tools/Tales of Alchemist/Create Sample Data")]
    public static void CreateSampleData()
    {
        // ให้ภาพทุกไฟล์เป็น Sprite แบบภาพเดียวก่อน ไม่งั้นจะได้แค่ชิ้นส่วนของภาพ
        ArtImportSettings.FixAll();

        CreateFolder("Assets/Data", "Ingredients");
        CreateFolder("Assets/Data", "Recipes");
        CreateFolder("Assets/Data", "Customers");

        // ---------- วัตถุดิบ 6 ชนิด ----------
        IngredientData fireRoot = CreateIngredient("Ing_FireRoot", "รากเพลิง",
            "รากไม้จากเชิงภูเขาไฟ กินแล้วร้อนวาบจากข้างใน ไล่ความหนาวได้แม้ผิงไฟแล้วไม่หาย",
            new Color(0.90f, 0.35f, 0.15f));

        IngredientData dawnFlower = CreateIngredient("Ing_DawnFlower", "ดอกแสงอรุณ",
            "ดอกไม้ที่บานแค่ตอนฟ้าสาง กลีบเก็บแสงแรกของวันไว้ ใช้ล้างคำสาปและไล่สิ่งชั่วร้าย",
            new Color(1.00f, 0.85f, 0.30f));

        IngredientData moonHerb = CreateIngredient("Ing_MoonHerb", "หญ้าแสงจันทร์",
            "หญ้าที่โตใต้แสงจันทร์เต็มดวง ช่วยให้ใจสงบ หลับสนิท",
            new Color(0.60f, 0.75f, 1.00f));

        IngredientData shadowShroom = CreateIngredient("Ing_ShadowShroom", "เห็ดเงา",
            "เห็ดจากถ้ำลึก เนื้อเย็นจัด ช่วยดับร้อน ลดไข้ และลดอาการบวมอักเสบ",
            new Color(0.45f, 0.25f, 0.60f));

        IngredientData silverSap = CreateIngredient("Ing_SilverSap", "ยางไม้เงิน",
            "ยางเหนียวสีเงินจากต้นไม้เก่าแก่กลางป่า ทาแล้วแผลปิดเร็ว เลือดหยุดไหล",
            new Color(0.80f, 0.82f, 0.86f));

        IngredientData lotusDew = CreateIngredient("Ing_LotusDew", "น้ำค้างใบบัว",
            "น้ำค้างที่เก็บจากใบบัวตอนเช้ามืด ชุ่มคอ ช่วยให้คอที่แห้งแสบกลับมาชุ่มชื้น",
            new Color(0.45f, 0.80f, 0.70f));

        // ---------- สูตรยา 4 สูตร ----------
        RecipeData frostCure = CreateRecipe("Rec_FrostCurseCure", "ยาสลายคำสาปเหมันต์",
            "คืนความอุ่นให้ร่างกาย และล้างคำสาปน้ำแข็งให้หมดไป",
            fireRoot, dawnFlower);

        RecipeData sweetDream = CreateRecipe("Rec_SweetDream", "ยาหลับฝันดี",
            "ไล่ฝันร้ายที่เกิดจากสิ่งชั่วร้าย ให้หลับสนิทยาวถึงเช้า",
            moonHerb, dawnFlower);

        RecipeData woundHealing = CreateRecipe("Rec_WoundHealing", "ยาสมานแผล",
            "ปิดแผลให้สนิท และดับอาการบวมแดงร้อน",
            silverSap, shadowShroom);

        RecipeData voiceRestore = CreateRecipe("Rec_VoiceRestore", "ยาคืนเสียง",
            "ทำให้คอชุ่มและอุ่นขึ้น เสียงกลับมาใสเหมือนเดิม",
            lotusDew, fireRoot);

        // ---------- ลูกค้า 2 คน คนละ 2 สถานการณ์ ----------
        CustomerData lia = CreateLia(frostCure, woundHealing);
        CustomerData bua = CreateBua(voiceRestore, sweetDream);

        // ---------- GameConfig ----------
        GameConfig config = LoadOrCreate<GameConfig>(ConfigPath);
        config.shopName = "ร้านยาจันทร์เสี้ยว";
        config.creditText = "พัฒนาโดย\nนาย จิรัฏฐ์ ผู้มีคุณ\n662110122";

        // ---------- หน้าเมนูหลัก ----------
        config.gameTitle = "Tales of Alchemist";
        config.menuBackground = LoadSprite(ArtFolder + "Menu.jpeg", config.menuBackground);
        config.titleRibbon = LoadSprite(SpriteFolder + "UI/UI_Ribbon.png", config.titleRibbon);
        config.menuButton = LoadSprite(SpriteFolder + "UI/UI_Button.png", config.menuButton);
        config.buttonHover = LoadSprite(SpriteFolder + "UI/UI_ButtonHover.png", config.buttonHover);
        config.buttonPressed = LoadSprite(SpriteFolder + "UI/UI_ButtonPressed.png", config.buttonPressed);
        config.panelFrame = LoadSprite(SpriteFolder + "UI/UI_ButtonPressed.png", config.panelFrame);
        config.scoreIcon = LoadSprite(SpriteFolder + "Props/Prop_Star.png", config.scoreIcon);
        config.guideName = "โกโก้";
        config.guidePortrait = LoadSprite(SpriteFolder + "Characters/Cat_Wave.png", config.guidePortrait);
        config.howToPlayLines = new List<string>
        {
            "สวัสดี! ฉันชื่อโกโก้ เป็นแมวประจำร้านนี้เอง มาดูวิธีเปิดร้านกันเถอะ",
            "1. ฟังลูกค้าเล่าอาการ คลิกที่กล่องข้อความเพื่ออ่านต่อ",
            "2. เลือกคำถามเพื่อถามรายละเอียด คำตอบของลูกค้าจะใบ้ว่าควรใช้วัตถุดิบอะไร",
            "3. เลือกวัตถุดิบ 2 อย่างแล้วกดปรุงยา ถ้าจำสูตรไม่ได้ เปิดตำรายาดูได้เลย",
            "4. ยื่นยาให้ลูกค้า ถ้ายาตรงกับอาการจะได้คะแนน",
            "5. ช่วยลูกค้าให้ครบทุกคน คะแนนรวมจะตัดสินว่าร้านของเราจะเป็นยังไงต่อไป"
        };
        config.customers = new List<CustomerData> { lia, bua };
        // เรียงวัตถุดิบสลับกัน ไม่ให้ตัวที่อยู่สูตรเดียวกันติดกัน
        config.ingredients = new List<IngredientData> { fireRoot, moonHerb, silverSap, dawnFlower, lotusDew, shadowShroom };
        config.recipes = new List<RecipeData> { frostCure, sweetDream, woundHealing, voiceRestore };
        config.ingredientsPerPotion = 2;
        config.passScore = 10;

        config.goodEndingTitle = "ร้านยาเลื่องชื่อ";
        config.goodEndingLines = new List<string>
        {
            "ข่าวเรื่องร้านยาของเราลือไปทั่วเมือง",
            "เช้าวันรุ่งขึ้น ลูกค้ามาต่อคิวยาวถึงหน้าประตู",
            "ดูท่าพรุ่งนี้จะยุ่งกว่าเดิมอีกแล้วสิ"
        };
        config.badEndingTitle = "ร้านเงียบเหงา";
        config.badEndingLines = new List<string>
        {
            "วันนี้ลูกค้าหลายคนกลับไปทั้งที่อาการยังไม่หาย",
            "เริ่มมีคนพูดกันว่าร้านนี้ปรุงยาไม่ได้เรื่อง",
            "พรุ่งนี้ต้องตั้งใจฟังลูกค้าให้มากกว่านี้"
        };
        config.shopBackground = LoadSprite(ArtFolder + "Background.jpeg", config.shopBackground);
        config.goodEndingImage = LoadSprite(ArtFolder + "HappyEnd.jpeg", config.goodEndingImage);
        config.badEndingImage = LoadSprite(ArtFolder + "BadEnd.jpeg", config.badEndingImage);
        config.ingredientSlot = LoadSprite(SpriteFolder + "UI/UI_Slot.png", config.ingredientSlot);
        config.ingredientSlotSelected = LoadSprite(SpriteFolder + "UI/UI_SlotSelected.png", config.ingredientSlotSelected);
        config.failedPotionIcon = LoadSprite(SpriteFolder + "Potions/Potion_Failed.png", config.failedPotionIcon);
        config.recipeBookPage = LoadSprite(SpriteFolder + "UI/UI_Parchment.png", config.recipeBookPage);
        config.closeIcon = LoadSprite(SpriteFolder + "UI/UI_Close.png", config.closeIcon);
        config.potBrewing = LoadSprite(SpriteFolder + "Props/Pot_Brewing.png", config.potBrewing);

        // เสียง (Assets/Audio)
        config.menuMusic = LoadSound("BGM_Menu", config.menuMusic);
        config.happyEndingMusic = LoadSound("BGM_HappyEnd", config.happyEndingMusic);
        config.badEndingMusic = LoadSound("BGM_BadEnd", config.badEndingMusic);
        config.clickSound = LoadSound("SFX_Click", config.clickSound);
        config.uiClickSound = LoadSound("SFX_UIClick", config.uiClickSound);
        config.doorBellSound = LoadSound("SFX_DoorBell", config.doorBellSound);
        config.selectSound = LoadSound("SFX_Select", config.selectSound);
        config.brewingSound = LoadSound("SFX_Brewing", config.brewingSound);
        config.successSound = LoadSound("SFX_Success", config.successSound);
        config.failSound = LoadSound("SFX_Fail", config.failSound);
        config.deliverSound = LoadSound("SFX_Deliver", config.deliverSound);
        config.coinSound = LoadSound("SFX_Coin", config.coinSound);
        config.wrongSound = LoadSound("SFX_Wrong", config.wrongSound);
        EditorUtility.SetDirty(config);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = config;
        EditorGUIUtility.PingObject(config);
        Debug.Log("สร้างข้อมูลตัวอย่างเรียบร้อย: วัตถุดิบ 6, สูตรยา 4, ลูกค้า 2, GameConfig 1");
    }

    // ลีอา นายพราน: มือเย็นเพราะคำสาป / แผลโดนหมาป่าข่วน
    static CustomerData CreateLia(RecipeData frostCure, RecipeData woundHealing)
    {
        CustomerData lia = LoadOrCreate<CustomerData>(CustomerFolder + "/Cus_01_Lia.asset");
        lia.customerName = "ลีอา";
        lia.title = "นายพรานจากเขาเหนือ";
        lia.placeholderColor = new Color(0.35f, 0.55f, 0.75f);
        lia.scoreIfCorrect = 10;
        lia.portrait = LoadSprite(SpriteFolder + "Characters/Lia_Talking.png", lia.portrait);
        lia.happyPortrait = LoadSprite(SpriteFolder + "Characters/Lia_Happy.png", lia.happyPortrait);
        lia.sadPortrait = LoadSprite(SpriteFolder + "Characters/Lia_Sad.png", lia.sadPortrait);

        CustomerSituation frost = new CustomerSituation
        {
            situationName = "มือเย็นเพราะคำสาป",
            portrait = LoadSprite(SpriteFolder + "Characters/Lia_Frozen.png", null),
            introLines = new List<string>
            {
                "สวัสดีค่ะ ที่นี่ร้านยาใช่ไหมคะ",
                "ฉันลงมาจากเขาทางเหนือ มือสองข้างเย็นเฉียบมาหลายวันแล้ว",
                "จับคันธนูยังแทบไม่ไหวเลยค่ะ ช่วยดูให้หน่อยนะคะ"
            },
            questions = new List<CustomerQuestion>
            {
                new CustomerQuestion
                {
                    question = "ลองผิงไฟดูหรือยัง ดีขึ้นบ้างไหม",
                    answer = "ลองแล้วค่ะ นั่งข้างกองไฟทั้งคืนก็ไม่หาย มันเหมือนเย็นมาจากข้างในเลย"
                },
                new CustomerQuestion
                {
                    question = "ก่อนจะเป็นแบบนี้ ไปเจออะไรมา",
                    answer = "ฉันไปจับก้อนผลึกสีฟ้าในถ้ำร้างค่ะ แล้วได้ยินเสียงกระซิบแปลก ๆ ยายเคยบอกว่าคำสาปมันกลัวแสงตอนเช้า"
                },
                new CustomerQuestion
                {
                    question = "เจ็บคอ หรือนอนไม่หลับด้วยไหม",
                    answer = "ไม่เลยค่ะ เสียงก็ปกติ นอนก็หลับ มีแค่มือเย็นอย่างเดียว"
                }
            },
            correctRecipe = frostCure,
            correctPotionLines = new List<string>
            {
                "มือเริ่มอุ่นแล้ว! ขยับนิ้วได้แล้วค่ะ",
                "ขอบคุณมากนะคะ กลับไปจะบอกคนในหมู่บ้านว่าร้านนี้เก่งมาก"
            },
            wrongPotionLines = new List<string>
            {
                "เอ๊ะ... มือยังเย็นอยู่เลยค่ะ",
                "สงสัยต้องลองไปหาร้านอื่นแล้วล่ะ"
            }
        };

        CustomerSituation wound = new CustomerSituation
        {
            situationName = "แผลโดนหมาป่าข่วน",
            portrait = LoadSprite(SpriteFolder + "Characters/Lia_Wounded.png", null),
            introLines = new List<string>
            {
                "สวัสดีค่ะ ขอโทษที่มาสภาพนี้นะคะ",
                "เมื่อวานโดนหมาป่าข่วนแขนตอนออกล่า แผลยังไม่ยอมปิดเลยค่ะ",
                "ตอนนี้แขนบวมแดง ร้อนผ่าวไปหมด"
            },
            questions = new List<CustomerQuestion>
            {
                new CustomerQuestion
                {
                    question = "ล้างแผลแล้วพันผ้าไว้หรือยัง",
                    answer = "พันแล้วค่ะ แต่เลือดก็ยังซึมออกมาเรื่อย ๆ แผลไม่ยอมปิดสักที"
                },
                new CustomerQuestion
                {
                    question = "รอบ ๆ แผลเป็นยังไงบ้าง",
                    answer = "บวมแดง จับแล้วร้อนจี๋เลยค่ะ ตอนนี้ตัวก็เริ่มรุม ๆ แล้ว"
                },
                new CustomerQuestion
                {
                    question = "หมาป่าตัวนั้นดูแปลก ๆ ไหม เหมือนโดนคำสาปหรือเปล่า",
                    answer = "ไม่หรอกค่ะ หมาป่าธรรมดานี่แหละ ตัวผอม ๆ คงหิวจัด"
                }
            },
            correctRecipe = woundHealing,
            correctPotionLines = new List<string>
            {
                "แผลปิดแล้ว! ความร้อนก็หายไปด้วย",
                "พรุ่งนี้กลับไปล่าได้แล้วค่ะ ขอบคุณมากนะคะ"
            },
            wrongPotionLines = new List<string>
            {
                "แผลยังแสบอยู่เลยค่ะ...",
                "เดี๋ยวฉันลองไปหาหมอในเมืองดูก่อนนะคะ"
            }
        };

        lia.situations = new List<CustomerSituation> { frost, wound };
        EditorUtility.SetDirty(lia);
        return lia;
    }

    // ป้าบัว แม่ค้าขนม: เสียงแหบ / ฝันร้าย
    static CustomerData CreateBua(RecipeData voiceRestore, RecipeData sweetDream)
    {
        CustomerData bua = LoadOrCreate<CustomerData>(CustomerFolder + "/Cus_02_Bua.asset");
        bua.customerName = "ป้าบัว";
        bua.title = "แม่ค้าขนมในตลาด";
        bua.placeholderColor = new Color(0.85f, 0.55f, 0.60f);
        bua.scoreIfCorrect = 10;
        bua.portrait = LoadSprite(SpriteFolder + "Characters/Bua_Talking.png", bua.portrait);
        bua.happyPortrait = LoadSprite(SpriteFolder + "Characters/Bua_Happy.png", bua.happyPortrait);
        bua.sadPortrait = LoadSprite(SpriteFolder + "Characters/Bua_Sad.png", bua.sadPortrait);

        CustomerSituation voice = new CustomerSituation
        {
            situationName = "เสียงแหบ",
            portrait = LoadSprite(SpriteFolder + "Characters/Bua_Hoarse.png", null),
            introLines = new List<string>
            {
                "สวัสดีจ้ะหลาน ป้าขายขนมอยู่ในตลาดนี่เอง",
                "ช่วงนี้ตะโกนเรียกลูกค้าทั้งวัน เสียงเลยแทบไม่เหลือ",
                "ไม่มีเสียงก็ขายของไม่ได้ ช่วยป้าหน่อยนะ"
            },
            questions = new List<CustomerQuestion>
            {
                new CustomerQuestion
                {
                    question = "คอเป็นยังไงบ้าง",
                    answer = "แห้งผากเลยจ้ะ กลืนน้ำลายทีก็แสบที เหมือนในคอไม่มีน้ำเลย"
                },
                new CustomerQuestion
                {
                    question = "อาการหนักช่วงไหน",
                    answer = "ตอนเช้า ๆ นี่แหละ อากาศเย็น ๆ คอยิ่งตีบ ได้จิบอะไรอุ่น ๆ ถึงจะค่อยยังชั่ว"
                },
                new CustomerQuestion
                {
                    question = "มีไข้ หรือตัวร้อนด้วยไหม",
                    answer = "ไม่มีจ้ะ ตัวไม่ร้อน กินได้ นอนหลับดี เป็นที่คออย่างเดียว"
                }
            },
            correctRecipe = voiceRestore,
            correctPotionLines = new List<string>
            {
                "อ้าว! เสียงกลับมาแล้ว!",
                "ขอบใจนะหลาน พรุ่งนี้ป้าจะเอาขนมมาฝาก"
            },
            wrongPotionLines = new List<string>
            {
                "แค่ก ๆ... เสียงยังไม่มาเลยจ้ะ",
                "ไม่เป็นไร ป้ากลับไปต้มน้ำขิงกินเองก่อนก็ได้"
            }
        };

        CustomerSituation dream = new CustomerSituation
        {
            situationName = "ฝันร้าย",
            portrait = LoadSprite(SpriteFolder + "Characters/Bua_Haunted.png", null),
            introLines = new List<string>
            {
                "หลานจ๋า ช่วยป้าด้วยเถอะ",
                "สามคืนแล้วที่ป้าฝันร้ายเรื่องเดิมซ้ำ ๆ สะดุ้งตื่นกลางดึกทุกคืน",
                "กลางวันเลยง่วงจนนั่งสัปหงกคาแผงขนม"
            },
            questions = new List<CustomerQuestion>
            {
                new CustomerQuestion
                {
                    question = "ฝันเห็นอะไร",
                    answer = "เห็นเงาดำ ๆ มายืนข้างเตียงจ้ะ เป็นตั้งแต่ป้าซื้อตุ๊กตาไม้เก่า ๆ จากพ่อค้าเร่มานั่นแหละ"
                },
                new CustomerQuestion
                {
                    question = "ตื่นแล้วหลับต่อได้ไหม",
                    answer = "ไม่ได้เลยจ้ะ ใจเต้นตึกตัก นอนพลิกไปพลิกมาจนเช้า"
                },
                new CustomerQuestion
                {
                    question = "มีไข้ หรือเจ็บตรงไหนไหม",
                    answer = "ไม่มีจ้ะ ร่างกายปกติดีทุกอย่าง มีแต่เรื่องนอนนี่แหละ"
                }
            },
            correctRecipe = sweetDream,
            correctPotionLines = new List<string>
            {
                "แค่ได้กลิ่นก็ใจสงบขึ้นเยอะเลย คืนนี้ป้าคงได้นอนเต็มอิ่ม",
                "ขอบใจนะหลาน เดี๋ยวป้าจะเอาตุ๊กตานั่นไปทิ้งด้วย"
            },
            wrongPotionLines = new List<string>
            {
                "ไม่รู้สิ... ใจป้ายังไม่สงบเลยจ้ะ",
                "คืนนี้คงต้องเปิดตะเกียงนอนอีกคืนแล้ว"
            }
        };

        bua.situations = new List<CustomerSituation> { voice, dream };
        EditorUtility.SetDirty(bua);
        return bua;
    }

    static IngredientData CreateIngredient(string fileName, string displayName, string description, Color color)
    {
        IngredientData ingredient = LoadOrCreate<IngredientData>(IngredientFolder + "/" + fileName + ".asset");
        ingredient.ingredientName = displayName;
        ingredient.description = description;
        ingredient.color = color;
        ingredient.icon = LoadSprite(SpriteFolder + "Ingredients/" + fileName + ".png", ingredient.icon);
        EditorUtility.SetDirty(ingredient);
        return ingredient;
    }

    static RecipeData CreateRecipe(string fileName, string potionName, string effect, IngredientData first, IngredientData second)
    {
        RecipeData recipe = LoadOrCreate<RecipeData>(RecipeFolder + "/" + fileName + ".asset");
        recipe.potionName = potionName;
        recipe.effectDescription = effect;
        recipe.ingredients = new List<IngredientData> { first, second };
        // ไฟล์ยาชื่อ Rec_xxx ใช้รูป Potion_xxx
        string potionImage = SpriteFolder + "Potions/" + fileName.Replace("Rec_", "Potion_") + ".png";
        recipe.potionIcon = LoadSprite(potionImage, recipe.potionIcon);
        EditorUtility.SetDirty(recipe);
        return recipe;
    }

    // โหลดรูปจากไฟล์ ถ้าไม่มีไฟล์นั้นใช้รูปเดิมที่ตั้งไว้
    static Sprite LoadSprite(string path, Sprite current)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        return sprite != null ? sprite : current;
    }

    // โหลดเสียงจาก Assets/Audio/<ชื่อ>.mp3 ถ้าไม่มีไฟล์ใช้ค่าเดิม
    static AudioClip LoadSound(string fileName, AudioClip current)
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + fileName + ".mp3");
        return clip != null ? clip : current;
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
