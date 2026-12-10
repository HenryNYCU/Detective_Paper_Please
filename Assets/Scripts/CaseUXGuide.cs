using TMPro;
using UnityEngine;

// Contextual, non-modal guidance. Never blocks dialogue, door, notes or records.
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

    void LateUpdate()
    {
        if (guideRoot==null || guideText==null) return;
        if (opening!=null && opening.introRoot!=null && opening.introRoot.activeInHierarchy)
        { if (guideGroup!=null)guideGroup.alpha=0f; return; }
        string msg = GetMessage();

        if (guideGroup != null)
        {
            guideGroup.alpha = string.IsNullOrEmpty(msg) ? 0f : 1f;
        }
        if (msg!=lastText) {lastText=msg;guideText.text=msg;}
    }

    private string GetMessage()
    {
        if (dayFlow!=null && dayFlow.IsNightOrTransitionVisible)
            return "夜晚行動｜依照畫面選擇一項。正式歸檔只在夜晚選擇「整理案件板」時進行。";
        if (records!=null && records.IsArchiveVisible)
            return "調查檔案｜選左側紀錄，點橘色底線搜尋相關證詞，常用詞也會記入筆記。";
        if (notebook!=null && notebook.IsOpened)
            return "筆記本｜可點擊已收錄的橘色字，直接用電腦搜尋相關訪談。";
        if (office!=null && office.computerPanel!=null && office.computerPanel.activeInHierarchy)
            return "訪談紀錄｜點橘色底線收錄調查詞語；「調查檔案」能搜尋及比較已取得資料。";
        if (dialogue!=null && dialogue.dialoguePanel!=null && dialogue.dialoguePanel.activeInHierarchy)
            return "訪談進行中｜聽取證詞並選擇你的回答；訪談結束後可重新查看原話。";
        if (dialogue!=null && dialogue.interviewEndPanel!=null && dialogue.interviewEndPanel.activeInHierarchy)
            return "訪談已結束｜筆錄正在保存，接著可以整理關鍵字與查詢紀錄。";
        if (dayFlow!=null && dayFlow.CanFinishVisitsToday)
            return "今日訪談已結束｜先檢查筆記或電腦，再按右下角進入夜晚行動。";
        if (dayFlow!=null && dayFlow.IsKnownVisitMissing)
            return "";
        int completed=0;
        foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
            if (log.completed) completed++;
        if (completed==0)
            return "訪客正在等候｜右側門框有白色微光，點擊門口開始訪談。";
        InvestigationDataManager d=InvestigationDataManager.Instance;
        bool hasNote=d!=null && (d.HasClue("police_car") || d.HasClue("argument") || d.HasClue("night") ||
                          d.HasClue("burning") || d.HasClue("husband") || d.HasClue("chen_rumor"));
        if (!hasNote)
            return "調查第 1 步｜點桌上電腦開啟訪談紀錄，找橘色底線並點擊搜尋、記下。";
        if (!CaseRecordsUI.DidNotebookSearch)
            return "調查第 2 步｜拉出底部筆記本，點收錄的橘色字，搜尋誰還談過這件事。";
        return "調查中｜新訪談會增加查詢結果。門框微光表示有人等候，可隨時點門接待。";
    }
}
