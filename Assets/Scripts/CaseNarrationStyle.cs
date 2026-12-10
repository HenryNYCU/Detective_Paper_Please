using TMPro;
using UnityEngine;

// UI presentation only. Never rewrites VisitData or dialogue text.
public class CaseNarrationStyle : MonoBehaviour
{
    public DialogueManager dialogue;
    public TMP_Text speakerLabel;
    private bool hidden;
    void Update()
    {
        if (dialogue == null || speakerLabel == null) return;
        bool shouldHide = dialogue.dialoguePanel != null && dialogue.dialoguePanel.activeSelf &&
            (speakerLabel.text == "旁白" || speakerLabel.text == "場景" || speakerLabel.text == "演出");
        if (shouldHide == hidden) return;
        hidden = shouldHide;
        speakerLabel.gameObject.SetActive(!shouldHide);
    }
    void OnDisable() { if (speakerLabel != null) speakerLabel.gameObject.SetActive(true); hidden = false; }
}
