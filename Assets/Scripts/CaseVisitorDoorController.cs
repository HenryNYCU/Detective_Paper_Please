using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Reception is optional in time: a visitor waits indefinitely, no R/J changes.
public class CaseVisitorDoorController : MonoBehaviour
{
    public CaseDayFlow flow;
    public DialogueManager dialogue;
    public OfficeInteraction office;
    public DeskNotebookUI notebook;
    public RectTransform doorHitArea;
    public Button doorButton;
    public CanvasGroup doorGlowGroup, knockWaveGroup;
    public Button endDayButton;
    public TMP_Text endDayLabel;
    public CanvasGroup waitingHintGroup;
    // UI-only: keep the actual resident stage hidden until the player accepts a visitor.
    public GameObject residentStage;
    private bool firstVisitPending;
    private bool previousPending;
    private bool knockDone;
    private Coroutine knockRoutine;

    void Awake()
    {
        // The existing scene has a separate root called 「居民」; hiding just the dialogue panel
        // does not hide this portrait. Capture the root while still active.
        if (residentStage == null) residentStage = GameObject.Find("居民");
        if (residentStage != null) residentStage.SetActive(false);
    }

    public void AwaitFirstVisit()
    {
        firstVisitPending = true;
        previousPending = false;
        knockDone = false;
    }

    void Update()
    {
        bool pending = firstVisitPending || (flow != null && flow.CanReceiveNextVisitor);
        // Resident artwork is visible only during an actual conversation.
        // In v4.1 it could remain visible behind notebook/computer panels after an interview.
        bool interviewOnScreen = dialogue != null && dialogue.dialoguePanel != null &&
            dialogue.dialoguePanel.activeInHierarchy;
        if (residentStage != null && residentStage.activeSelf != interviewOnScreen)
            residentStage.SetActive(interviewOnScreen);
        bool free = IsDeskFree();
        if (!pending) { previousPending = false; knockDone = false; }
        if (pending && !previousPending) { previousPending = true; knockDone = false; }
        bool showDoor = pending && free;
        if (doorButton != null && doorButton.gameObject.activeSelf != showDoor) doorButton.gameObject.SetActive(showDoor);
        if (waitingHintGroup!=null)
        {
            waitingHintGroup.alpha=showDoor ? .95f : 0f;
            waitingHintGroup.blocksRaycasts=false;
            waitingHintGroup.interactable=false;
        }
        if (showDoor)
        {
            if (!knockDone) { knockDone = true; if (knockRoutine != null) StopCoroutine(knockRoutine); knockRoutine = StartCoroutine(KnockOnce()); }
            if (doorGlowGroup != null)
            {
                float alpha = .27f + .25f * (Mathf.Sin(Time.unscaledTime * 2.1f) + 1f) * .5f;
                doorGlowGroup.alpha = alpha;
            }
        }
        if (endDayButton != null)
        {
            bool canEnd = flow != null && flow.CanFinishVisitsToday && free;
            bool missing = flow != null && flow.IsKnownVisitMissing && free;
            if (endDayButton.gameObject.activeSelf != (canEnd || missing)) endDayButton.gameObject.SetActive(canEnd || missing);
            endDayButton.interactable = canEnd;
            if (endDayLabel != null)
                endDayLabel.text = missing ? "開發版｜林書遠訪談尚待匯入" : "今日訪談結束｜進入夜晚";
        }
    }

    private bool IsDeskFree()
    {
        if (dialogue != null)
        {
            if (dialogue.dialoguePanel != null && dialogue.dialoguePanel.activeSelf) return false;
            if (dialogue.interviewEndPanel != null && dialogue.interviewEndPanel.activeSelf) return false;
        }
        if (office != null && office.computerPanel != null && office.computerPanel.activeSelf) return false;
        if (notebook != null && notebook.IsOpened) return false;
        if (CaseRecordsUI.Instance!=null && CaseRecordsUI.Instance.IsArchiveVisible) return false;
        if (flow != null && flow.IsNightOrTransitionVisible) return false;
        return true;
    }

    private IEnumerator KnockOnce()
    {
        if (knockWaveGroup == null) yield break;
        for (int i=0;i<2;i++)
        {
            knockWaveGroup.alpha=1f;
            yield return new WaitForSecondsRealtime(.17f);
            knockWaveGroup.alpha=0f;
            yield return new WaitForSecondsRealtime(.22f);
        }
    }

    public void OpenDoor()
    {
        if (!IsDeskFree()) return;
        if (doorGlowGroup != null) doorGlowGroup.alpha = 0f;
        if (residentStage != null) residentStage.SetActive(true);
        if (firstVisitPending)
        {
            firstVisitPending=false;
            previousPending=false;
            VisitData first = flow != null && flow.day1Visits != null && flow.day1Visits.Length > 0 ? flow.day1Visits[0] : dialogue.currentVisit;
            if (dialogue != null && first != null) dialogue.BeginVisit(first);
        }
        else if (flow != null && flow.CanReceiveNextVisitor) flow.NextStep();
        if (doorButton != null) doorButton.gameObject.SetActive(false);
    }

    public void FinishDay()
    {
        if (flow != null && flow.CanFinishVisitsToday && IsDeskFree())
        { CaseExperienceAudio.TryPlay("click"); flow.NextStep(); }
    }
}
