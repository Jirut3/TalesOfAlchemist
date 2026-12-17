using UnityEngine;
using UnityEngine.UI;

// แสดงตัวลูกค้า: รูป (หรือสี่เหลี่ยมสีแทนรูป) ชื่อ และฉายา
public class CustomerView : MonoBehaviour
{
    Image portraitImage;
    GameObject namePlate;
    Text nameText;
    CustomerData customer;

    public void Build(Transform canvas)
    {
        RectTransform portraitArea = UIBuilder.CreatePanel(canvas, "CustomerArea", Color.clear, new Vector2(0.05f, 0.42f), new Vector2(0.40f, 0.91f));
        portraitImage = UIBuilder.CreateImage(portraitArea, "Portrait", null, Color.white);

        RectTransform plate = UIBuilder.CreatePanel(canvas, "CustomerName", UIColors.Panel, new Vector2(0.08f, 0.33f), new Vector2(0.37f, 0.42f));
        UIBuilder.StylePanel(plate.GetComponent<Image>());
        namePlate = plate.gameObject;
        nameText = UIBuilder.CreateText(plate, "", 32, Color.white, TextAnchor.MiddleCenter);
        nameText.rectTransform.offsetMin = new Vector2(30, 8);
        nameText.rectTransform.offsetMax = new Vector2(-30, -8);
        UIBuilder.AddTextOutline(nameText);

        Hide();
    }

    // ลูกค้าเข้าร้าน: ใช้รูปของสถานการณ์ ถ้าไม่มีใช้รูปปกติ
    public void Show(CustomerData newCustomer, CustomerSituation situation)
    {
        customer = newCustomer;
        portraitImage.gameObject.SetActive(true);
        namePlate.SetActive(true);

        Sprite sprite = situation.portrait != null ? situation.portrait : customer.portrait;
        UIBuilder.SetSprite(portraitImage, sprite, customer.placeholderColor);

        nameText.text = "<b>" + customer.customerName + "</b>\n<size=24>" + customer.title + "</size>";
    }

    // เปลี่ยนสีหน้าตามผลยา (ถ้ามีรูปอารมณ์นั้น)
    public void ShowReaction(bool isHappy)
    {
        Sprite sprite = isHappy ? customer.happyPortrait : customer.sadPortrait;
        if (sprite != null) UIBuilder.SetSprite(portraitImage, sprite, customer.placeholderColor);
    }

    public void Hide()
    {
        portraitImage.gameObject.SetActive(false);
        namePlate.SetActive(false);
    }
}
