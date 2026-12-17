using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// แสดงตัวลูกค้า: รูป (หรือสี่เหลี่ยมสีแทนรูป) ชื่อ และฉายา
// รูปกับป้ายชื่ออยู่ในกลุ่มเดียวกัน เพื่อเฟดเข้า-ออกพร้อมกันตอนลูกค้าเข้า/ออกร้าน
public class CustomerView : MonoBehaviour
{
    CanvasGroup group;
    Image portraitImage;
    Text nameText;
    Text titleText;
    CustomerData customer;

    public void Build(Transform parent)
    {
        RectTransform root = UIBuilder.CreatePanel(parent, "Customer", Color.clear, Vector2.zero, Vector2.one);
        group = root.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        RectTransform portraitArea = UIBuilder.CreatePanel(root, "PortraitArea", Color.clear, new Vector2(0.05f, 0.42f), new Vector2(0.40f, 0.91f));
        portraitImage = UIBuilder.CreateImage(portraitArea, "Portrait", null, Color.white);

        // ป้ายชื่อ: ชื่อ (บน ตัวทอง) + ฉายา (ล่าง) แยกเป็น 2 ข้อความ แต่ละอันย่อขนาดเองให้พอดีกรอบ
        RectTransform plate = UIBuilder.CreatePanel(root, "CustomerName", UIColors.Panel, new Vector2(0.07f, 0.315f), new Vector2(0.38f, 0.425f));
        UIBuilder.StylePanel(plate.GetComponent<Image>());

        nameText = UIBuilder.CreateText(plate, "", 34, UIColors.Highlight, TextAnchor.MiddleCenter);
        nameText.fontStyle = FontStyle.Bold;
        PlaceInPlate(nameText, 0.48f, 1f);

        titleText = UIBuilder.CreateText(plate, "", 24, Color.white, TextAnchor.MiddleCenter);
        PlaceInPlate(titleText, 0f, 0.52f);

        Hide();
    }

    // วางข้อความเป็นแถบแนวนอนในป้ายชื่อ (yMin-yMax เป็นสัดส่วนความสูง) เว้นขอบไม่ให้ทับกรอบ
    static void PlaceInPlate(Text text, float yMin, float yMax)
    {
        RectTransform rect = text.rectTransform;
        rect.anchorMin = new Vector2(0f, yMin);
        rect.anchorMax = new Vector2(1f, yMax);
        rect.offsetMin = new Vector2(36, yMin == 0f ? 14 : 0);
        rect.offsetMax = new Vector2(-36, yMax == 1f ? -12 : 0);
        UIBuilder.AddTextOutline(text);
    }

    // ใส่รูปและชื่อของลูกค้า (ยังมองไม่เห็นจนกว่าจะ FadeIn)
    // ใช้รูปของสถานการณ์ ถ้าไม่มีใช้รูปปกติ
    public void Show(CustomerData newCustomer, CustomerSituation situation)
    {
        customer = newCustomer;
        group.gameObject.SetActive(true);
        group.alpha = 0f;

        Sprite sprite = situation.portrait != null ? situation.portrait : customer.portrait;
        UIBuilder.SetSprite(portraitImage, sprite, customer.placeholderColor);

        nameText.text = customer.customerName;
        titleText.text = customer.title;
    }

    // ลูกค้าค่อย ๆ ปรากฏ
    public IEnumerator FadeIn(float duration)
    {
        yield return Fade(0f, 1f, duration);
    }

    // ลูกค้าค่อย ๆ หายไป (ออกจากร้าน)
    public IEnumerator FadeOut(float duration)
    {
        yield return Fade(group.alpha, 0f, duration);
        Hide();
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }

    // เปลี่ยนสีหน้าตามผลยา (ถ้ามีรูปอารมณ์นั้น)
    public void ShowReaction(bool isHappy)
    {
        Sprite sprite = isHappy ? customer.happyPortrait : customer.sadPortrait;
        if (sprite != null) UIBuilder.SetSprite(portraitImage, sprite, customer.placeholderColor);
    }

    public void Hide()
    {
        group.gameObject.SetActive(false);
    }
}
