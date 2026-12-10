using System.Collections;
using TMPro;
using UnityEngine;

// The intro consists solely of confirmed premise information; VisitData remains unchanged.
public class CaseOpeningSequence : MonoBehaviour
{
    public static CaseOpeningSequence Instance { get; private set; }
    public GameObject introRoot, dispatchPanel;
    public TMP_Text narrativeText;
    public CanvasGroup curtainGroup;
    public CaseVisitorDoorController door;
    public DialogueManager dialogue;
    private Coroutine narration;
    private bool completed;

    public static bool ShouldDelayFirstVisit { get { return Instance != null && Instance.enabled && !Instance.completed; } }

    void Awake()
    {
        Instance = this;
        completed = false;
        // Scene originally auto-started Claire; keep all interview visuals hidden until door click.
        if (dialogue != null)
        {
            if (dialogue.dialoguePanel != null) dialogue.dialoguePanel.SetActive(false);
            if (dialogue.choicePanel != null) dialogue.choicePanel.SetActive(false);
            if (dialogue.interviewEndPanel != null) dialogue.interviewEndPanel.SetActive(false);
            if (dialogue.residentPortrait != null) dialogue.residentPortrait.SetActive(false);
        }
        if (introRoot != null) introRoot.SetActive(true);
        if (dispatchPanel != null) dispatchPanel.SetActive(false);
        if (curtainGroup != null) curtainGroup.alpha = 1f;
    }
    void Start() { narration = StartCoroutine(ShowOpening()); }
    void OnDestroy() { if (Instance == this) Instance = null; }

    private IEnumerator ShowOpening()
    {
        if (narrativeText == null) yield break;
        string[] pages = {
            "一名在小鎮診所工作的護理師失蹤了。",
            "一週過去，仍然沒有下落。",
            "市警局派遣探長，接手這起失蹤案件。",
            "外地來的探長下了車，一整條街的目光盯著你。"
        };
        int pageIndex=0;
        foreach (string page in pages)
        {
            if (pageIndex==0) CaseExperienceAudio.TryPlay("arrival");
            if (pageIndex==3) CaseExperienceAudio.TryPlay("footsteps");
            pageIndex++;
            narrativeText.text = page;
            narrativeText.alpha = 0f;
            for (float t=0; t<.6f; t+=Time.unscaledDeltaTime)
            { narrativeText.alpha = Mathf.Clamp01(t/.6f); yield return null; }
            narrativeText.alpha=1f;
            yield return new WaitForSecondsRealtime(1.8f);
            for (float t=0; t<.4f; t+=Time.unscaledDeltaTime)
            { narrativeText.alpha = 1-Mathf.Clamp01(t/.4f); yield return null; }
        }
        narrativeText.gameObject.SetActive(false);
        if (dispatchPanel != null) dispatchPanel.SetActive(true);
        CaseExperienceAudio.TryPlay("paper");
        narration = null;
    }

    public void SkipOpening() { EnterOffice(); }
    public void EnterOffice()
    {
        if (completed) return;
        completed = true;
        if (narration != null) StopCoroutine(narration);
        narration = null;
        if (introRoot != null) introRoot.SetActive(false);
        if (door != null) door.AwaitFirstVisit();
        CaseFeedbackToast.TryShow("右側門口有白色微光，點擊門口接待第一位來訪者。", 3f);
    }
}
