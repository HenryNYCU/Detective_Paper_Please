using UnityEngine;

// Explain R/J only after player makes their first choice; HUD remains visible throughout office gameplay.
public class CaseStatFirstHint : MonoBehaviour
{
    public DialogueManager dialogue;
    private int startR, startJ;
    private bool initialized, shown;
    void Update()
    {
        if (dialogue == null || shown || dialogue.dialoguePanel == null) return;
        if (!initialized) { startR = dialogue.Reputation; startJ = dialogue.Justice; initialized = true; return; }
        if (dialogue.Reputation == startR && dialogue.Justice == startJ) return;
        shown = true;
        CaseFeedbackToast.TryShow("聲譽＝鎮民對你的信任；公正＝調查判斷是否審慎。每個回答都可能付出代價。", 5f);
    }
}
