using TMPro;
using UnityEngine;

// Non-modal, choice-neutral guidance. The original VisitData is never edited.
public sealed class CaseUXGuide : MonoBehaviour
{
    public GameObject guideRoot;
    public CanvasGroup guideGroup;
    public TMP_Text guideText;
    public DialogueManager dialogue;
    public CaseDayFlow dayFlow;
    public CaseOpeningSequence opening;
    public OfficeInteraction office;
    public DeskNotebookUI notebook;
    public CaseRecordsUI records;
    private string lastText;

    private void LateUpdate()
    {
        if (guideRoot==null || guideText==null) return;
        if (opening!=null && opening.introRoot!=null && opening.introRoot.activeInHierarchy)
        { if (guideGroup!=null) guideGroup.alpha=0f; return; }
        string message=GetMessage();
        if (guideGroup!=null)guideGroup.alpha=string.IsNullOrWhiteSpace(message)?0f:1f;
        if (message!=lastText) { lastText=message;guideText.text=message; }
    }

    private string GetMessage()
    {
        if (dayFlow!=null && dayFlow.IsNightOrTransitionVisible)
            return "夜晚可選一項行動；只有選擇「整理案件板」才會正式歸檔。";
        if (records!=null && records.IsArchiveVisible)
            return "調查工作站｜下方可選兩到三個已收錄詞語，分析待查問題；左側可查閱證詞。";
        if (notebook!=null && notebook.IsOpened)
            return "筆記本｜已收錄的詞語可點擊，帶入電腦的調查組合區。";
        if (office!=null && office.computerPanel!=null && office.computerPanel.activeInHierarchy)
            return "調查工作站｜可查閱證詞、組合線索及檢視已取得的證物。";
        if (dialogue!=null && dialogue.dialoguePanel!=null && dialogue.dialoguePanel.activeInHierarchy)
            return "訪談進行中｜聽取證詞並選擇回應；完成後可回看原話。";
        if (dialogue!=null && dialogue.interviewEndPanel!=null && dialogue.interviewEndPanel.activeInHierarchy)
            return "訪談結束，紀錄正在保存。";
        if (dayFlow!=null && dayFlow.CanFinishVisitsToday)
            return "今日訪談已結束。可繼續整理資料，或進入夜晚行動。";
        // Missing/unfinished VisitData is a developer condition, not a player-facing instruction.
        if (dayFlow!=null && dayFlow.IsKnownVisitMissing) return "";
        int finished=0;
        foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
            if (log.completed) finished++;
        if (finished==0)
            return "有訪客等候。右側門口可點擊，開始第一場訪談。";
        InvestigationDataManager data=InvestigationDataManager.Instance;
        bool hasNotes=data!=null && (data.HasClue("police_car") || data.HasClue("argument") ||
            data.HasClue("night") || data.HasClue("burning") || data.HasClue("husband") || data.HasClue("chen_rumor"));
        if (!hasNotes)
            return "桌上的電腦可查看已完成訪談；橘色底線詞語可收錄到筆記。";
        return "筆記本中的詞語可帶入電腦，選兩到三項即可分析待查方向。";
    }
}
