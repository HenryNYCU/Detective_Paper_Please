using TMPro;
using UnityEngine;

// 示範進度：Day 1 三訪談 -> 夜晚擇一 -> Day 2 訪談。
// 沿用原本 DialogueManager、VisitData、訪談紀錄與教學。
// 請把 NextStep、NightOrganize、NightPatrol 綁到新 UI 按鈕。
public class CaseDayFlow : MonoBehaviour
{
    [Header("原本的系統")]
    public DialogueManager dialogueManager;
    public OfficeInteraction officeInteraction;
    public DeskNotebookUI deskNotebook;
    public InvestigationTutorial investigationTutorial;

    [Header("依照劇本順序拖入 VisitData")]
    public VisitData[] day1Visits;
    public VisitData[] day2Visits;
    public VisitData[] day3Visits;
    public VisitData[] day4Visits;
    public VisitData[] day5Visits;
    public VisitData[] day6Visits;

    [Header("流程介面")]
    public GameObject nextVisitButton;
    public TMP_Text nextVisitButtonText;
    public GameObject nightActionPanel;
    public TMP_Text flowStatusText;
    public TMP_Text nightStatusText;
    public GameObject morningTransitionPanel;
    public TMP_Text morningTransitionText;
    [Header("巡街過場（同一 Scene 的獨立場景畫面）")]
    public GameObject patrolScenePanel;
    public TMP_Text patrolSceneText;

    [Header("初始狀態")]
    [Range(1, 7)] public int currentDay = 1;
    public int currentVisitIndex = 0;

    [Header("統一接待流程（只改 UI，不改劇情）")]
    public bool useDoorReception = true;
    public bool CanReceiveNextVisitor
    {
        get
        {
            VisitData[] visits = GetVisits(currentDay);
            return readyForNext && !blockedByEnding && visits != null && currentVisitIndex + 1 < visits.Length;
        }
    }
    public bool IsKnownVisitMissing
    {
        get
        {
            VisitData[] visits = GetVisits(currentDay);
            return currentDay == 2 && readyForNext && visits != null && visits.Length < 3 &&
                currentVisitIndex + 1 >= visits.Length;
        }
    }
    public bool CanFinishVisitsToday
    {
        get
        {
            VisitData[] visits = GetVisits(currentDay);
            // Do not offer night transition while the known Day 2 third visit is still missing.
            if (currentDay == 2 && (visits == null || visits.Length < 3)) return false;
            return readyForNext && !blockedByEnding && visits != null && currentVisitIndex + 1 >= visits.Length;
        }
    }
    public bool IsNightOrTransitionVisible
    {
        get
        {
            return (nightActionPanel != null && nightActionPanel.activeSelf) ||
                (morningTransitionPanel != null && morningTransitionPanel.activeSelf) ||
                (patrolScenePanel != null && patrolScenePanel.activeSelf);
        }
    }

    private bool waitingForInterviewEnd;
    private bool readyForNext;
    private bool nightChosen;
    private bool blockedByEnding;

    private static readonly int[] DailyReputationLoss = { 0, 5, 6, 7, 8, 9, 10 };
    private static readonly int[] PublicOpinionPercent = { 0, 40, 62, 78, 85, 88, 91, 91 };
    private static readonly string[] DayTitles = {
        "", "流言先到", "證物與黑夜", "風向", "窗外的耳朵",
        "長官駕到", "最後一夜", "審判日"
    };

    void Start()
    {
        if (nextVisitButton != null) nextVisitButton.SetActive(false);
        if (nightActionPanel != null) nightActionPanel.SetActive(false);
        if (morningTransitionPanel != null) morningTransitionPanel.SetActive(false);
        if (patrolScenePanel != null) patrolScenePanel.SetActive(false);
        waitingForInterviewEnd = true;
        readyForNext = false;
        RenderStatus();

        // DialogueManager.Start 仍負責開始第一位居民（原 Inspector 的 currentVisit）。
        // 這裡不重複呼叫 BeginVisit，以免克萊兒逐字稿重複。
    }

    void Update()
    {
        // UI_REFRESH_V2：按鈕只在訪談已完成、且沒有開啟工具或過場時出現。
        if (!useDoorReception) RefreshNextVisitVisibility();
        else if (nextVisitButton != null && nextVisitButton.activeSelf) nextVisitButton.SetActive(false);
        if (!waitingForInterviewEnd || dialogueManager == null) return;
        if (dialogueManager.interviewEndPanel == null ||
            !dialogueManager.interviewEndPanel.activeSelf) return;

        // 只接受與目前 Day / index 相符的訪談完成事件。
        VisitData[] visits = GetVisits(currentDay);
        if (visits == null || currentVisitIndex >= visits.Length ||
            visits[currentVisitIndex] == null ||
            dialogueManager.currentVisit != visits[currentVisitIndex]) return;

        waitingForInterviewEnd = false;
        readyForNext = true;
        VisitData finishedVisit = dialogueManager.currentVisit;
        CaseVisitArchive.Complete(finishedVisit);
        OnVisitCompleted(finishedVisit);
        // 不要立即顯示：還須等待訪談結束動畫，且工具介面必須關閉。
        if (nextVisitButtonText != null)
            nextVisitButtonText.text = currentVisitIndex + 1 < visits.Length
                ? "接待下一位居民" : "結束今日訪談";
        if (deskNotebook != null) deskNotebook.UnlockNotebook();
        if (currentVisitIndex == 0 && currentDay == 1)
            CaseFeedbackToast.TryShow("筆錄已保存。可查看下方筆記本，或到電腦檢索訪談紀錄。", 3.8f);
        RenderStatus();
    }

    private void RefreshNextVisitVisibility()
    {
        if (nextVisitButton == null) return;
        bool canShow = readyForNext && !blockedByEnding;
        if (dialogueManager != null)
        {
            canShow &= dialogueManager.interviewEndPanel == null ||
                       !dialogueManager.interviewEndPanel.activeSelf;
            canShow &= dialogueManager.dialoguePanel == null ||
                       !dialogueManager.dialoguePanel.activeSelf;
        }
        if (officeInteraction != null && officeInteraction.computerPanel != null)
            canShow &= !officeInteraction.computerPanel.activeSelf;
        if (deskNotebook != null) canShow &= !deskNotebook.IsOpened;
        if (investigationTutorial != null && investigationTutorial.tutorialPanel != null)
            canShow &= !investigationTutorial.tutorialPanel.activeSelf;
        if (nightActionPanel != null) canShow &= !nightActionPanel.activeSelf;
        if (morningTransitionPanel != null) canShow &= !morningTransitionPanel.activeSelf;
        if (patrolScenePanel != null) canShow &= !patrolScenePanel.activeSelf;
        if (nextVisitButton.activeSelf != canShow) nextVisitButton.SetActive(canShow);
    }

    private void OnVisitCompleted(VisitData visit)
    {
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null || visit == null) return;

        // 沈醫生確實交出空瓶，依劇本開放診所後巷；但 E1 尚未因此直接完成。
        if (visit.visitId == "D2_Doctor")
        {
            data.AddClue("sedative_bottle", "沈醫生的證物");
            data.SetFlag("clinic_alley_unlocked");
            CaseFeedbackToast.TryShow("新增證物：鎮靜劑空瓶。診所後巷已列為可調查地點；E1 尚未完成。", 4f);
        }
    }

    public void NextStep()
    {
        if (!readyForNext || blockedByEnding) return;
        if (investigationTutorial != null &&
            investigationTutorial.tutorialPanel != null &&
            investigationTutorial.tutorialPanel.activeSelf)
        {
            CaseFeedbackToast.TryShow("請先完成畫面上的教學，或按「略過」，再接待下一位。");
            return;
        }
        if (officeInteraction != null && officeInteraction.computerPanel != null &&
            officeInteraction.computerPanel.activeSelf)
        {
            CaseFeedbackToast.TryShow("請先關閉電腦，再進入下一段訪談。");
            return;
        }
        if (deskNotebook != null) deskNotebook.CloseNotebook();

        readyForNext = false;
        if (nextVisitButton != null) nextVisitButton.SetActive(false);
        VisitData[] visits = GetVisits(currentDay);
        if (visits == null) return;

        // Day 2 正式劇本還有林書遠訪談；不能用兩位居民直接跳過他。
        if (currentDay == 2 && visits.Length < 3 && currentVisitIndex + 1 >= visits.Length)
        {
            readyForNext = true;
            if (nextVisitButtonText != null) nextVisitButtonText.text = "待加入林書遠訪談";
            CaseFeedbackToast.TryShow("Day 2 還有林書遠的正式訪談。為避免改變劇情，暫不進入第二夜。", 5f);
            return;
        }

        currentVisitIndex++;
        if (currentVisitIndex < visits.Length)
        {
            BeginCurrentVisit();
        }
        else
        {
            ShowNightActions();
        }
        RenderStatus();
    }

    private void BeginCurrentVisit()
    {
        VisitData[] visits = GetVisits(currentDay);
        if (visits == null || currentVisitIndex < 0 || currentVisitIndex >= visits.Length ||
            visits[currentVisitIndex] == null)
        {
            CaseFeedbackToast.TryShow("這一天的訪談資料尚未設定，不會跳過劇情。");
            Debug.LogError("Day " + currentDay + " VisitData 未設定");
            return;
        }
        if (officeInteraction != null && officeInteraction.documentsHotspot != null)
            officeInteraction.documentsHotspot.SetActive(false);
        if (deskNotebook != null) deskNotebook.LockNotebook();
        waitingForInterviewEnd = true;
        dialogueManager.BeginVisit(visits[currentVisitIndex]);
    }

    private void ShowNightActions()
    {
        nightChosen = false;
        if (nightActionPanel != null) nightActionPanel.SetActive(true);
        if (nightStatusText != null)
            nightStatusText.text = "Day " + currentDay + "｜夜晚行動（只能選擇一項）\n" +
                "整理案件板：歸檔當日已取得的線索，公正 +2\n" +
                "巡街聽民意：聲譽 +5，無新證物\n" +
                (currentDay == 1 ? "外出調查：Day 1 尚未開放" : "外出調查：前往已解鎖地點；當晚不能整理");
        CaseFeedbackToast.TryShow("夜晚只有一次行動機會。選擇後，當天聲譽仍會自然下降。", 4f);
    }

    public void NightOrganize()
    {
        if (!CanChooseNight()) return;
        int count = CaseEvidenceArchive.Instance != null
            ? CaseEvidenceArchive.Instance.FileCollectedCluesAsPending() : 0;
        ApplyNightChoice(0, 2, "已整理案件板：" + count + " 條新線索標記為「待查」。公正 +2。");
    }

    public void NightPatrol()
    {
        if (!CanChooseNight()) return;
        ApplyNightChoice(5, 0, "你觀察到村民的反應。聲譽 +5；沒有取得新的證物。");
        // 先展示街道過場畫面，讓玩家真的感覺自己離開了辦公室。
        if (!blockedByEnding && patrolScenePanel != null)
        {
            patrolScenePanel.SetActive(true);
            if (morningTransitionPanel != null) morningTransitionPanel.SetActive(false);
            if (patrolSceneText != null)
                patrolSceneText.text = "夜晚｜巡街聽民意\n\n村民的議論仍未停歇。\n這次你觀察到的是他們的態度，沒有取得新的證物。\n\n聲譽 +5；今日結束時照常扣除聲譽。";
        }
    }

    public void FinishPatrolView()
    {
        if (patrolScenePanel != null) patrolScenePanel.SetActive(false);
        if (!blockedByEnding && morningTransitionPanel != null)
            morningTransitionPanel.SetActive(true);
    }

    // 切換外出場景前，交給 Location Scene 完成夜晚結算，避免雙重扣除。
    // 若尚未建立地圖，請先不綁定此按鈕。
    public void NightExplore()
    {
        if (!CanChooseNight()) return;
        if (currentDay == 1)
        {
            CaseFeedbackToast.TryShow("Day 1 夜晚只能整理案件板或巡街。外出調查將在 Day 2 開放。");
            return;
        }
        CaseFeedbackToast.TryShow("外出探索場景尚待接線。這次不會消耗夜晚機會。");
    }

    private bool CanChooseNight()
    {
        if (nightChosen || blockedByEnding || nightActionPanel == null ||
            !nightActionPanel.activeSelf) return false;
        return true;
    }

    private void ApplyNightChoice(int deltaR, int deltaJ, string result)
    {
        nightChosen = true;
        if (dialogueManager != null)
        {
            dialogueManager.ApplyCaseStatChange(deltaR, deltaJ);
            dialogueManager.ApplyCaseStatChange(-DailyReputationLoss[currentDay], 0);
        }
        CaseFeedbackToast.TryShow(result + " 日結聲譽 -" + DailyReputationLoss[currentDay] + "。", 5f);
        if (nightActionPanel != null) nightActionPanel.SetActive(false);
        if (dialogueManager != null && (dialogueManager.Reputation <= 0 || dialogueManager.Justice <= 0))
        {
            blockedByEnding = true;
            if (morningTransitionPanel != null) morningTransitionPanel.SetActive(true);
            if (morningTransitionText != null)
                morningTransitionText.text = dialogueManager.Reputation <= 0
                    ? "聲譽歸零：村民將你趕出了小鎮。\n結局：眾口的處刑"
                    : "公正歸零：長官將你調走。\n結局：失控的審判";
            return;
        }
        currentDay++;
        currentVisitIndex = 0;
        if (morningTransitionPanel != null) morningTransitionPanel.SetActive(true);
        if (morningTransitionText != null)
            morningTransitionText.text = "Day " + currentDay + "｜" + DayTitles[Mathf.Min(7, currentDay)] +
                "\n\n隔天早晨。鎮上對林書遠的懷疑持續擴散。\n" +
                "目前民意傾向：" + PublicOpinionPercent[Mathf.Min(7, currentDay)] + "%\n\n按『開始新的一天』繼續。";
        RenderStatus();
    }

    public void StartMorning()
    {
        if (blockedByEnding) return;
        if (morningTransitionPanel != null) morningTransitionPanel.SetActive(false);
        VisitData[] visits = GetVisits(currentDay);
        if (visits == null || visits.Length == 0)
        {
            CaseFeedbackToast.TryShow("Day " + currentDay + " 的劇本與場景尚未匯入，先保留現有進度。", 5f);
            return;
        }
        BeginCurrentVisit();
        RenderStatus();
    }

    private VisitData[] GetVisits(int day)
    {
        switch (day)
        {
            case 1: return day1Visits;
            case 2: return day2Visits;
            case 3: return day3Visits;
            case 4: return day4Visits;
            case 5: return day5Visits;
            case 6: return day6Visits;
            default: return null;
        }
    }

    private void RenderStatus()
    {
        if (flowStatusText == null) return;
        int day = Mathf.Clamp(currentDay, 1, 7);
        flowStatusText.text = "Day " + day + "｜" + DayTitles[day] +
            "　　村民認為林書遠有罪：" + PublicOpinionPercent[day] + "%";
    }
}
