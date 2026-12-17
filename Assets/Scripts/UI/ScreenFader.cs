using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// ม่านสีดำเต็มจอ สำหรับเฟดเปลี่ยนหน้าจอ (ระหว่างเฟดจะกันการคลิก)
public class ScreenFader : MonoBehaviour
{
    Image overlay;

    public void Build(Transform canvas)
    {
        overlay = UIBuilder.CreatePanel(canvas, "ScreenFader", Color.black, Vector2.zero, Vector2.one).GetComponent<Image>();
        overlay.raycastTarget = true;
        SetAlpha(0f);
    }

    // จอดำทันที (ใช้ตอนเปิดเกม)
    public void SetBlack()
    {
        SetAlpha(1f);
    }

    // จอค่อย ๆ มืดลง
    public IEnumerator FadeOut(float duration)
    {
        yield return Fade(0f, 1f, duration);
    }

    // จอค่อย ๆ สว่างขึ้น
    public IEnumerator FadeIn(float duration)
    {
        yield return Fade(1f, 0f, duration);
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        overlay.gameObject.SetActive(true); // กันการคลิกตลอดช่วงเฟด
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            overlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetAlpha(to);
    }

    // ถ้าโปร่งใสหมดให้ปิดไปเลย จะได้ไม่บังการคลิก
    void SetAlpha(float alpha)
    {
        overlay.color = new Color(0f, 0f, 0f, alpha);
        overlay.gameObject.SetActive(alpha > 0f);
    }
}
