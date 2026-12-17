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
    CustomerData customer;

    public void Build(Transform parent)
    {
        RectTransform root = UIBuilder.CreatePanel(parent, "Customer", Color.clear, Vector2.zero, Vector2.one);
        group = root.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        RectTransform portraitArea = UIBuilder.CreatePanel(root, "PortraitArea", Color.clear, new Vector2(0.05f, 0.42f), new Vector2(0.40f, 0.91f));
        portraitImage = UIBuilder.CreateImage(portraitArea, "Portrait", null, Color.white);

        RectTransform plate = UIBuilder.CreatePanel(root, "CustomerName", UIColors.Panel, new Vector2(0.08f, 0.33f), new Vector2(0.37f, 0.42f));
        UIBuilder.StylePanel(plate.GetComponent<Image>());
        nameText = UIBuilder.CreateText(plate, "", 32, Color.white, TextAnchor.MiddleCenter);
        nameText.rectTransform.offsetMin = new Vector2(30, 8);
        nameText.rectTransform.offsetMax = new Vector2(-30, -8);
        UIBuilder.AddTextOutline(nameText);

        Hide();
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

        nameText.text = "<b>" + customer.customerName + "</b>\n<size=24>" + customer.title + "</size>";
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
