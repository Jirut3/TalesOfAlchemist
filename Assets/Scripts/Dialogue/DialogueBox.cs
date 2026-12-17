using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// กล่องบทพูดด้านล่างจอ แสดงบทพูดทีละบรรทัด คลิกเพื่อไปบรรทัดถัดไป
// มีป้ายชื่อคนพูดที่มุมซ้ายบน (ว่าง = บทบรรยาย ไม่แสดงป้าย)
public class DialogueBox : MonoBehaviour
{
    GameObject box;
    Text dialogueText;
    Text continueHintText;
    GameObject speakerTag;
    Text speakerText;

    // บทพูดที่กำลังแสดง (null = ไม่ได้อยู่ระหว่างแสดงทีละบรรทัด)
    List<string> lines;
    int lineIndex;
    Action onFinished;

    public void Build(Transform canvas)
    {
        Button boxButton = UIBuilder.CreateButton(canvas, "", UIColors.Dialogue, 0, OnClicked);
        box = boxButton.gameObject;
        box.name = "DialogueBox";
        UIBuilder.StylePanel(boxButton.image);
        UIBuilder.MuteClickSound(boxButton); // มีเสียงเฉพาะตอนเลื่อนบรรทัดจริง ๆ

        RectTransform boxRect = boxButton.GetComponent<RectTransform>();
        boxRect.anchorMin = new Vector2(0.03f, 0.03f);
        boxRect.anchorMax = new Vector2(0.97f, 0.30f);
        boxRect.offsetMin = Vector2.zero;
        boxRect.offsetMax = Vector2.zero;

        dialogueText = boxButton.GetComponentInChildren<Text>();
        UIBuilder.SetFontSize(dialogueText, 34);
        dialogueText.alignment = TextAnchor.UpperLeft;
        dialogueText.lineSpacing = 1.1f;
        dialogueText.rectTransform.offsetMin = new Vector2(60, 50);
        dialogueText.rectTransform.offsetMax = new Vector2(-60, -45);

        continueHintText = UIBuilder.CreateText(box.transform, "คลิกเพื่อไปต่อ >>", 24, new Color(1f, 0.9f, 0.6f, 0.8f), TextAnchor.LowerRight);
        continueHintText.rectTransform.offsetMin = new Vector2(40, 22);
        continueHintText.rectTransform.offsetMax = new Vector2(-50, -10);
        continueHintText.enabled = false;

        BuildSpeakerTag();
    }

    // ป้ายชื่อคนพูด วางทับขอบบนซ้ายของกล่อง
    void BuildSpeakerTag()
    {
        RectTransform tag = UIBuilder.CreatePanel(box.transform, "SpeakerTag", UIColors.Book, new Vector2(0, 1), new Vector2(0, 1));
        tag.pivot = new Vector2(0, 0.5f);
        tag.sizeDelta = new Vector2(380, 64);
        tag.anchoredPosition = new Vector2(50, 0);
        UIBuilder.StylePanel(tag.GetComponent<Image>());

        speakerText = UIBuilder.CreateText(tag, "", 30, UIColors.Highlight, TextAnchor.MiddleCenter);
        speakerText.fontStyle = FontStyle.Bold;
        speakerText.rectTransform.offsetMin = new Vector2(20, 4);
        speakerText.rectTransform.offsetMax = new Vector2(-20, -4);
        UIBuilder.AddTextOutline(speakerText);

        speakerTag = tag.gameObject;
        speakerTag.SetActive(false);
    }

    // ซ่อนหรือแสดงกล่องบทพูด (เช่น ซ่อนตอนอยู่หน้าเมนู)
    public void SetVisible(bool visible)
    {
        box.SetActive(visible);
    }

    // แสดงบทพูดทีละบรรทัด เมื่อคลิกผ่านครบทุกบรรทัดจะเรียก whenFinished
    public void ShowLines(List<string> newLines, Action whenFinished, string speaker = "")
    {
        SetSpeaker(speaker);
        lines = newLines;
        lineIndex = 0;
        onFinished = whenFinished;

        if (lines.Count == 0)
        {
            Finish();
            return;
        }

        dialogueText.text = lines[0];
        continueHintText.enabled = true;
    }

    // แสดงข้อความเดียว ไม่ต้องคลิกไปต่อ
    public void ShowMessage(string message, string speaker = "")
    {
        SetSpeaker(speaker);
        lines = null;
        continueHintText.enabled = false;
        dialogueText.text = message;
    }

    void SetSpeaker(string speaker)
    {
        speakerTag.SetActive(!string.IsNullOrEmpty(speaker));
        speakerText.text = speaker;
    }

    void OnClicked()
    {
        if (lines == null) return;

        UIBuilder.PlayClickSound();
        lineIndex++;
        if (lineIndex < lines.Count)
            dialogueText.text = lines[lineIndex];
        else
            Finish();
    }

    void Finish()
    {
        lines = null;
        continueHintText.enabled = false;
        onFinished();
    }
}
