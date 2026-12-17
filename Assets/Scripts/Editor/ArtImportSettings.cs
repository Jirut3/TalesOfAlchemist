using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// ตั้งค่าการนำเข้าภาพใน Assets/Art ให้เป็น Sprite แบบภาพเดียว (Single)
// เหตุผล: Unity 6 ในโปรเจกต์ 2D นำเข้าภาพใหม่เป็นแบบ Multiple แล้วตัดภาพเป็นชิ้นเล็ก ๆ เอง
// ทำให้ตัวละครในเกมแสดงแค่บางส่วน (เช่น Bua_Talking ถูกตัดเป็น 22 ชิ้น)
public class ArtImportSettings : AssetPostprocessor
{
    const string ArtFolder = "Assets/Art";

    // กรอบ UI ที่ยืดได้โดยมุมไม่เบี้ยว (9-slice): ซ้าย ล่าง ขวา บน (พิกเซล)
    static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
    {
        { "UI_Button", new Vector4(50, 38, 50, 38) },
        { "UI_ButtonHover", new Vector4(50, 38, 50, 38) },
        { "UI_ButtonPressed", new Vector4(50, 38, 50, 38) },
        { "UI_Parchment", new Vector4(60, 60, 60, 60) },
    };

    // ภาพที่นำเข้าใหม่ใน Assets/Art ตั้งค่าให้อัตโนมัติ
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ArtFolder + "/")) return;
        Apply((TextureImporter)assetImporter, assetPath);
    }

    // ภาพที่มีอยู่แล้ว: ตั้งค่าใหม่ทั้งหมด (Create Sample Data เรียกเมนูนี้ให้เองก่อนผูกภาพ)
    [MenuItem("Tools/Tales of Alchemist/Fix Art Import Settings")]
    public static void FixAll()
    {
        int fixedCount = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && Apply(importer, path))
            {
                importer.SaveAndReimport();
                fixedCount++;
            }
        }
        Debug.Log("ตั้งค่าการนำเข้าภาพใหม่ " + fixedCount + " ไฟล์");
    }

    // คืนค่า true ถ้ามีการเปลี่ยนค่า
    static bool Apply(TextureImporter importer, string path)
    {
        bool changed = false;

        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            changed = true;
        }
        if (importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.spriteImportMode = SpriteImportMode.Single;
            changed = true;
        }
        if (importer.mipmapEnabled)
        {
            importer.mipmapEnabled = false; // ภาพ UI ไม่ต้องใช้ mipmap
            changed = true;
        }
        if (!importer.alphaIsTransparency)
        {
            importer.alphaIsTransparency = true;
            changed = true;
        }

        Vector4 border;
        if (Borders.TryGetValue(Path.GetFileNameWithoutExtension(path), out border) && importer.spriteBorder != border)
        {
            importer.spriteBorder = border;
            changed = true;
        }

        return changed;
    }
}
