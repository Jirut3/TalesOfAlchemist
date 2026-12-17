using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// ฟังก์ชันช่วยสร้าง UI ด้วยโค้ด (แผง ข้อความ ปุ่ม)
public static class UIBuilder
{
    // ฟอนต์ที่ใช้กับข้อความทั้งหมด ต้องตั้งค่าก่อนเรียกฟังก์ชันอื่น
    public static Font font;

    // แผงสี่เหลี่ยมสีเดียว วางตามสัดส่วนของ parent (0 ถึง 1)
    public static RectTransform CreatePanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false; // แผงไม่ต้องรับการคลิก

        return rect;
    }

    // ข้อความที่ขยายเต็มพื้นที่ของ parent
    public static Text CreateText(Transform parent, string content, int size, Color color, TextAnchor alignment)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(20, 10);
        rect.offsetMax = new Vector2(-20, -10);

        Text text = go.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;

        return text;
    }

    // ข้อความสำหรับใส่ในแผงที่เรียงของจากบนลงล่าง
    public static Text CreateLabel(Transform parent, string content, int size, float height)
    {
        Text text = CreateText(parent, content, size, Color.white, TextAnchor.MiddleCenter);
        SetHeight(text.gameObject, height);
        return text;
    }

    // ปุ่มสีพร้อมข้อความ สีตัวอักษรเลือกให้อ่านง่ายตามสีปุ่ม
    public static Button CreateButton(Transform parent, string label, Color color, float height, UnityAction onClick)
    {
        GameObject go = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        SetHeight(go, height);

        Button button = go.GetComponent<Button>();
        button.onClick.AddListener(onClick);

        CreateText(go.transform, label, 30, ReadableTextColor(color), TextAnchor.MiddleCenter);
        return button;
    }

    // กำหนดความสูงของ UI ที่อยู่ใน VerticalLayoutGroup
    static void SetHeight(GameObject go, float height)
    {
        LayoutElement layout = go.AddComponent<LayoutElement>();
        layout.minHeight = height;
        layout.preferredHeight = height;
    }

    // พื้นสว่างใช้ตัวอักษรดำ พื้นมืดใช้ตัวอักษรขาว
    public static Color ReadableTextColor(Color background)
    {
        float brightness = 0.299f * background.r + 0.587f * background.g + 0.114f * background.b;
        return brightness > 0.5f ? Color.black : Color.white;
    }
}
