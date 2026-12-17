using UnityEngine;
using UnityEngine.UI;

// แสดงตัวลูกค้า: รูป (หรือสี่เหลี่ยมสีแทนรูป) ชื่อ และฉายา
public class CustomerView : MonoBehaviour
{
    Image portraitImage;
    Text nameText;

    public void Build(Transform canvas)
    {
        RectTransform portrait = UIBuilder.CreatePanel(canvas, "CustomerPortrait", Color.white, new Vector2(0.10f, 0.45f), new Vector2(0.35f, 0.88f));
        portraitImage = portrait.GetComponent<Image>();

        RectTransform nameArea = UIBuilder.CreatePanel(canvas, "CustomerName", Color.clear, new Vector2(0.03f, 0.35f), new Vector2(0.42f, 0.45f));
        nameText = UIBuilder.CreateText(nameArea, "", 34, Color.white, TextAnchor.MiddleCenter);

        Hide();
    }

    public void Show(CustomerData customer)
    {
        portraitImage.gameObject.SetActive(true);

        if (customer.portrait != null)
        {
            portraitImage.sprite = customer.portrait;
            portraitImage.color = Color.white;
        }
        else
        {
            portraitImage.sprite = null;
            portraitImage.color = customer.placeholderColor;
        }

        nameText.text = "<b>" + customer.customerName + "</b>\n<size=24>" + customer.title + "</size>";
    }

    public void Hide()
    {
        portraitImage.gameObject.SetActive(false);
        nameText.text = "";
    }
}
