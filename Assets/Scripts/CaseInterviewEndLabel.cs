using TMPro;
using UnityEngine;

// Replaces the current person's name in an existing result animation, instead of hard-coded Claire.
public class CaseInterviewEndLabel : MonoBehaviour
{
    public DialogueManager dialogue;
    public TMP_Text heading;
    void OnEnable()
    {
        if (dialogue == null || dialogue.currentVisit == null) return;
        string person = dialogue.currentVisit.displayName;
        if (heading != null) heading.text = person + "｜訪談已記錄";
        foreach (TMP_Text t in GetComponentsInChildren<TMP_Text>(true))
        {
            if (t == null || t == heading) continue;
            if (t.text.Contains("克萊兒")) t.text = t.text.Replace("克萊兒", person);
        }
        CaseExperienceAudio.TryPlay("paper");
    }
}
