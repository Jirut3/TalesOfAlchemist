using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// กล่องบทพูดด้านล่างจอ แสดงบทพูดทีละบรรทัด คลิกเพื่อไปบรรทัดถัดไป
public class DialogueBox : MonoBehaviour
{
    Text dialogueText;
    Text continueHintText;

    // บทพูดที่กำลังแสดง (null = ไม่ได้อยู่ระหว่างแสดงทีละบรรทัด)
    List<string> lines;
    int lineIndex;
    Action onFinished;

    public void Build(Transform canvas)
    {
        Button box = UIBuilder.CreateButton(canvas, "", UIColors.Dialogue, 0, OnClicked);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = new Vector2(0.03f, 0.04f);
        boxRect.anchorMax = new Vector2(0.97f, 0.32f);
        boxRect.offsetMin = Vector2.zero;
        boxRect.offsetMax = Vector2.zero;

        dialogueText = box.GetComponentInChildren<Text>();
        dialogueText.fontSize = 34;
        dialogueText.alignment = TextAnchor.UpperLeft;
        dialogueText.rectTransform.offsetMin = new Vector2(40, 50);
        dialogueText.rectTransform.offsetMax = new Vector2(-40, -30);

        continueHintText = UIBuilder.CreateText(box.transform, "คลิกเพื่อไปต่อ >>", 24, new Color(1f, 1f, 1f, 0.6f), TextAnchor.LowerRight);
        continueHintText.enabled = false;
    }

    // แสดงบทพูดทีละบรรทัด เมื่อคลิกผ่านครบทุกบรรทัดจะเรียก whenFinished
    public void ShowLines(List<string> newLines, Action whenFinished)
    {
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
    public void ShowMessage(string message)
    {
        lines = null;
        continueHintText.enabled = false;
        dialogueText.text = message;
    }

    void OnClicked()
    {
        if (lines == null) return;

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
