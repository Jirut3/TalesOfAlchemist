using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// ฟังก์ชันช่วยสร้าง UI ด้วยโค้ด (Canvas แผง ข้อความ ปุ่ม)
public static class UIBuilder
{
    // ฟอนต์ที่ใช้กับข้อความทั้งหมด ต้องตั้งค่าก่อนเรียกฟังก์ชันอื่น
    public static Font font;

    // เสียงคลิกของทุกปุ่ม (AudioManager ตั้งค่าให้)
    public static UnityAction onButtonClick;

    public static void PlayClickSound()
    {
        if (onButtonClick != null) onButtonClick();
    }

    // ปิดเสียงคลิกของปุ่มที่มีเสียงเฉพาะของตัวเอง (เช่น ช่องวัตถุดิบ ปุ่มปรุงยา)
    public static void MuteClickSound(Button button)
    {
        button.onClick.RemoveListener(PlayClickSound);
    }

    // ธีม: รูปปุ่มและกรอบแผง (ถ้าเป็น null จะใช้สีแทน)
    static Sprite buttonSprite;
    static Sprite buttonHoverSprite;
    static Sprite buttonPressedSprite;
    static Sprite panelSprite;

    public static void SetTheme(GameConfig config)
    {
        buttonSprite = config.menuButton;
        buttonHoverSprite = config.buttonHover;
        buttonPressedSprite = config.buttonPressed;
        panelSprite = config.panelFrame;
    }

    // ปุ่มตามธีม: primary = ปุ่มหลัก (ตัวหนังสือสีทอง)
    public static Button CreateThemedButton(Transform parent, string label, bool primary, float height, UnityAction onClick)
    {
        Button button = CreateButton(parent, label, primary ? UIColors.Action : UIColors.Book, height, onClick);
        Text text = button.GetComponentInChildren<Text>();
        text.color = primary ? UIColors.Highlight : Color.white;
        AddTextOutline(text);

        // เว้นขอบให้ตัวหนังสือไม่ทับกรอบปุ่ม (ข้อความยาวจะย่อลงเองแทน)
        text.rectTransform.offsetMin = new Vector2(28, 8);
        text.rectTransform.offsetMax = new Vector2(-28, -8);

        if (buttonSprite != null)
        {
            SetSprite(button.image, buttonSprite, Color.white);
            button.image.pixelsPerUnitMultiplier = 1.6f; // กรอบบางลง เหมาะกับปุ่มเตี้ย

            // เปลี่ยนรูปตอนชี้/กด แทนการเปลี่ยนสี
            button.transition = Selectable.Transition.SpriteSwap;
            SpriteState states = new SpriteState();
            states.highlightedSprite = buttonHoverSprite;
            states.pressedSprite = buttonPressedSprite;
            states.disabledSprite = buttonPressedSprite;
            button.spriteState = states;
        }
        return button;
    }

    // ใส่กรอบตามธีมให้แผง (กล่องบทพูด แผงตัวเลือก แถบบน)
    public static void StylePanel(Image image)
    {
        if (panelSprite == null) return;
        SetSprite(image, panelSprite, Color.white);
        image.pixelsPerUnitMultiplier = 1.3f;
    }

    // สร้าง Canvas ขนาดอ้างอิง 1920x1080 พร้อม EventSystem ให้ปุ่มรับการคลิกได้
    public static Transform CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // โปรเจกต์นี้ใช้ Input System แบบใหม่ จึงใช้ InputSystemUIInputModule
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            eventSystem.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        return canvasObject.transform;
    }

    // แผงที่เรียงปุ่มและข้อความจากบนลงล่างอัตโนมัติ
    public static RectTransform CreateListPanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        RectTransform panel = CreatePanel(parent, name, color, anchorMin, anchorMax);

        VerticalLayoutGroup layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(20, 20, 20, 20);
        layout.spacing = 15;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        return panel;
    }

    // แถวที่เรียงปุ่มจากซ้ายไปขวา กว้างเท่ากัน
    public static RectTransform CreateRow(Transform parent, float height)
    {
        GameObject go = new GameObject("Row", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        SetHeight(go, height);

        HorizontalLayoutGroup layout = go.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 15;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        return go.GetComponent<RectTransform>();
    }

    // รูปภาพที่ขยายเต็มพื้นที่ของ parent โดยรักษาสัดส่วนภาพ
    // ถ้าไม่มี sprite จะเป็นสี่เหลี่ยมสี fallbackColor แทน
    public static Image CreateImage(Transform parent, string name, Sprite sprite, Color fallbackColor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = go.GetComponent<Image>();
        SetSprite(image, sprite, fallbackColor);
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    // รูปภาพสำหรับใส่ในแผงที่เรียงของอัตโนมัติ (กำหนดขนาดเอง)
    public static Image CreateLayoutImage(Transform parent, Sprite sprite, Color fallbackColor, float width, float height)
    {
        Image image = CreateImage(parent, "Image", sprite, fallbackColor);
        LayoutElement layout = image.gameObject.AddComponent<LayoutElement>();
        layout.minWidth = width;
        layout.preferredWidth = width;
        layout.minHeight = height;
        layout.preferredHeight = height;
        return image;
    }

    // ขอบดำรอบตัวหนังสือ ให้อ่านง่ายเมื่ออยู่บนภาพ
    public static void AddTextOutline(Text text)
    {
        Outline outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        outline.effectDistance = new Vector2(2, -2);
    }

    // หน้าต่างป๊อปอัป: พื้นมืดเต็มจอ (คลิกแล้วปิด) + หน้ากระดาษตรงกลาง
    // คืนค่าหน้ากระดาษ ส่วนตัวป๊อปอัปทั้งก้อนคือ page.parent
    // พื้นมืดกับหน้ากระดาษต้องเป็น "พี่น้อง" กัน ไม่ใช่กระดาษอยู่ข้างในพื้นมืด
    // ไม่งั้นคลิกบนกระดาษ (เช่น ลากแถบเสียง) จะส่งต่อไปถึงพื้นมืด แล้วป๊อปอัปปิดเอง
    public static RectTransform CreatePopup(Transform parent, string name, Sprite pageSprite, Vector2 pageMin, Vector2 pageMax, UnityAction onClose)
    {
        RectTransform popup = CreatePanel(parent, name, Color.clear, Vector2.zero, Vector2.one);

        Button dim = CreateButton(popup, "", UIColors.Dim, 0, onClose);
        dim.gameObject.name = "Dim";
        RectTransform dimRect = dim.GetComponent<RectTransform>();
        dimRect.anchorMin = Vector2.zero;
        dimRect.anchorMax = Vector2.one;
        dimRect.offsetMin = Vector2.zero;
        dimRect.offsetMax = Vector2.zero;

        RectTransform page = CreatePanel(popup, "Page", UIColors.Parchment, pageMin, pageMax);
        Image pageImage = page.GetComponent<Image>();
        SetSprite(pageImage, pageSprite, UIColors.Parchment);
        pageImage.raycastTarget = true; // คลิกบนกระดาษไม่ปิดป๊อปอัป

        return page;
    }

    // ปุ่ม X มุมขวาบนของ parent
    public static Button CreateCloseButton(Transform parent, Sprite icon, UnityAction onClick)
    {
        Button close = CreateButton(parent, icon != null ? "" : "X", UIColors.Back, 0, onClick);
        RectTransform rect = close.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);
        rect.sizeDelta = new Vector2(80, 80);
        rect.anchoredPosition = new Vector2(-25, -25);

        if (icon != null)
        {
            close.image.sprite = icon;
            close.image.color = Color.white;
            close.image.preserveAspect = true;
        }
        return close;
    }

    // ใส่รูปให้ Image ถ้าไม่มีรูปใช้สีแทน
    // รูปที่มีขอบ 9-slice (เช่น กรอบปุ่ม กระดาษ) จะยืดแบบมุมไม่เบี้ยว
    public static void SetSprite(Image image, Sprite sprite, Color fallbackColor)
    {
        image.sprite = sprite;
        image.color = sprite != null ? Color.white : fallbackColor;
        image.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
    }

    // ลบทุกอย่างที่อยู่ข้างใน parent
    public static void ClearChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            child.gameObject.SetActive(false); // ซ่อนทันที เพราะ Destroy จะลบจริงตอนจบเฟรม
            Object.Destroy(child.gameObject);
        }
    }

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
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;
        SetFontSize(text, size);

        return text;
    }

    // ตั้งขนาดตัวอักษร: ถ้าข้อความยาวเกินกรอบ ตัวอักษรจะย่อลงเองให้พอดี (Best Fit)
    // ย่อได้เหลือเล็กสุดราว 60% ของขนาดที่ตั้งไว้
    public static void SetFontSize(Text text, int size)
    {
        text.fontSize = size;
        text.resizeTextForBestFit = true;
        text.resizeTextMaxSize = size;
        text.resizeTextMinSize = Mathf.Max(14, Mathf.RoundToInt(size * 0.6f));
    }

    // แถบเลื่อนค่า 0 ถึง 1 (ใช้ปรับความดังเสียง) ขยายเต็มพื้นที่ของ parent
    public static Slider CreateSlider(Transform parent, float value, UnityAction<float> onChanged)
    {
        GameObject go = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // ราง (คลิกตรงไหนของรางก็ได้) และแถบสีที่เติมตามค่า
        RectTransform track = CreatePanel(go.transform, "Track", new Color(0.25f, 0.15f, 0.10f, 0.85f), new Vector2(0, 0.35f), new Vector2(1, 0.65f));
        track.GetComponent<Image>().raycastTarget = true;
        RectTransform fillArea = CreatePanel(go.transform, "FillArea", Color.clear, new Vector2(0, 0.35f), new Vector2(1, 0.65f));
        RectTransform fill = CreatePanel(fillArea, "Fill", UIColors.Highlight, Vector2.zero, Vector2.one);

        // ปุ่มจับสำหรับลาก
        RectTransform handleArea = CreatePanel(go.transform, "HandleArea", Color.clear, Vector2.zero, Vector2.one);
        handleArea.offsetMin = new Vector2(16, 0);
        handleArea.offsetMax = new Vector2(-16, 0);
        RectTransform handle = CreatePanel(handleArea, "Handle", UIColors.Action, Vector2.zero, new Vector2(0, 1));
        handle.sizeDelta = new Vector2(32, 0);
        Image handleImage = handle.GetComponent<Image>();
        handleImage.raycastTarget = true;
        Outline handleOutline = handle.gameObject.AddComponent<Outline>();
        handleOutline.effectColor = UIColors.Highlight;
        handleOutline.effectDistance = new Vector2(2, -2);

        Slider slider = go.GetComponent<Slider>();
        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImage;
        slider.value = value;
        slider.onValueChanged.AddListener(onChanged);
        return slider;
    }

    // ข้อความสำหรับใส่ในแผงที่เรียงของจากบนลงล่าง
    public static Text CreateLabel(Transform parent, string content, int size, float height)
    {
        Text text = CreateText(parent, content, size, Color.white, TextAnchor.MiddleCenter);
        text.rectTransform.offsetMin = new Vector2(10, 0); // ใช้ความสูงเต็มที่ ตัวอักษรจะได้ไม่ถูกย่อโดยไม่จำเป็น
        text.rectTransform.offsetMax = new Vector2(-10, 0);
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
        button.onClick.AddListener(PlayClickSound);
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
