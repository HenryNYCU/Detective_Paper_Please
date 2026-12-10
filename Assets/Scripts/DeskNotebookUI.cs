using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

// UI_REFRESH_V2：沿用原場景中的 DeskNotebookManager，不重建進度與線索資料。
// 筆記本像抽屜，從畫面下方滑出；電腦開啟時依然可操作。
public class DeskNotebookUI : MonoBehaviour
{
    [Header("筆記本")]
    public GameObject notebookHotspot;
    public GameObject notebookPanel;
    public TMP_Text notebookPagesText;
    public TMP_Text pageHintText;
    public int visibleEntriesPerPage = 2;

    [Header("底部滑動（由更新工具設定）")]
    public RectTransform slidingPanel;
    public TMP_Text pullTabText;
    public float openY = 0f;
    public float animationSeconds = 0.27f;

    private int activeTab; // 0 全部／1 人物／2 時間地點／3 文件證物
    public void ShowAll() { ChangeTab(0); }
    public void ShowPeople() { ChangeTab(1); }
    public void ShowTimeline() { ChangeTab(2); }
    public void ShowDocuments() { ChangeTab(3); }
    private void ChangeTab(int tab)
    {
        activeTab = tab;
        currentPage = 0;
        RefreshNotebook();
        CaseExperienceAudio.TryPlay("page");
    }

    private bool unlocked;
    private bool opened;
    private bool showedNotebookHint;
    private int currentPage;
    private int observedClueSignature = int.MinValue;
    private Coroutine animationRoutine;
    private readonly List<CaseClueCatalog.Entry> visible = new List<CaseClueCatalog.Entry>();

    public bool IsOpened { get { return opened; } }

    void Awake()
    {
        if (slidingPanel == null && notebookPanel != null)
            slidingPanel = notebookPanel.GetComponent<RectTransform>();
        if (notebookPanel != null) notebookPanel.SetActive(false);
        if (notebookHotspot != null) notebookHotspot.SetActive(false);
    }

    public void UnlockNotebook()
    {
        unlocked = true;
        if (notebookHotspot != null) notebookHotspot.SetActive(true);
        UpdatePullTab();
    }

    public void LockNotebook()
    {
        unlocked = false;
        if (notebookHotspot != null) notebookHotspot.SetActive(false);
        CloseImmediately();
    }

    public void OpenNotebook()
    {
        if (!unlocked || notebookPanel == null || notebookPagesText == null) return;
        if (opened) return;
        opened = true;
        currentPage = 0;
        RefreshNotebook();
        notebookPanel.SetActive(true);
        notebookPanel.transform.SetAsLastSibling();
        if (notebookHotspot != null) notebookHotspot.transform.SetAsLastSibling();
        CaseExperienceAudio.TryPlay("page");
        if (slidingPanel != null)
        {
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            slidingPanel.anchoredPosition = new Vector2(slidingPanel.anchoredPosition.x, -slidingPanel.rect.height - 16f);
            animationRoutine = StartCoroutine(SlideTo(openY, false));
        }
        UpdatePullTab();
        if (!showedNotebookHint)
        {
            showedNotebookHint = true;
            CaseFeedbackToast.TryShow("這是你記下的調查詞語。點橘色字，電腦就會搜尋相關訪談；記下的話仍可能只是傳聞。", 4f);
        }
    }

    public void ToggleNotebook()
    {
        if (opened) CloseNotebook();
        else OpenNotebook();
    }

    public void CloseNotebook()
    {
        if (!opened) return;
        opened = false;
        if (slidingPanel == null) CloseImmediately();
        else
        {
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            animationRoutine = StartCoroutine(SlideTo(-slidingPanel.rect.height - 16f, true));
        }
        UpdatePullTab();
    }

    private void CloseImmediately()
    {
        opened = false;
        if (animationRoutine != null) StopCoroutine(animationRoutine);
        animationRoutine = null;
        if (notebookPanel != null) notebookPanel.SetActive(false);
        UpdatePullTab();
    }

    private IEnumerator SlideTo(float targetY, bool disableAfter)
    {
        float startY = slidingPanel.anchoredPosition.y;
        float duration = Mathf.Max(.05f, animationSeconds);
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            slidingPanel.anchoredPosition = new Vector2(slidingPanel.anchoredPosition.x, Mathf.Lerp(startY, targetY, ease));
            yield return null;
        }
        slidingPanel.anchoredPosition = new Vector2(slidingPanel.anchoredPosition.x, targetY);
        if (disableAfter && !opened) notebookPanel.SetActive(false);
        animationRoutine = null;
    }

    private void UpdatePullTab()
    {
        if (pullTabText != null) pullTabText.text = opened ? "↓ 收起筆記" : "↑ 拉出筆記本";
        // 按鈕必須保持啟用，否則開啟電腦後無法把筆記本拉上來。
        if (notebookHotspot != null && unlocked && !notebookHotspot.activeSelf)
            notebookHotspot.SetActive(true);
    }

    public void NextPage()
    {
        int maxPage = Mathf.Max(0, Mathf.CeilToInt((float)visible.Count / Mathf.Max(1, visibleEntriesPerPage)) - 1);
        currentPage = Mathf.Min(maxPage, currentPage + 1);
        RenderPage();
    }

    public void PreviousPage()
    {
        currentPage = Mathf.Max(0, currentPage - 1);
        RenderPage();
    }

    // Keep an already opened notebook in sync with research terms collected in another UI.
    // No dependence on the older ClueNotebook script or the player's manual refresh.
    void Update()
    {
        if (!opened || Time.frameCount % 12 != 0) return;
        InvestigationDataManager d = InvestigationDataManager.Instance;
        if (d == null) return;
        int signature = 17;
        foreach (CaseClueCatalog.Entry e in CaseClueCatalog.Entries)
            if (d.HasClue(e.id)) unchecked { signature = signature * 31 + e.id.GetHashCode(); }
        if (signature != observedClueSignature) RefreshNotebook();
    }

    public void RefreshNotebook()
    {
        RebuildEntries();
        RenderPage();
        observedClueSignature = CurrentSignature();
    }
    private int CurrentSignature()
    {
        InvestigationDataManager d = InvestigationDataManager.Instance;
        if (d == null) return int.MinValue;
        int signature = 17;
        foreach (CaseClueCatalog.Entry e in CaseClueCatalog.Entries)
            if (d.HasClue(e.id)) unchecked { signature = signature * 31 + e.id.GetHashCode(); }
        return signature;
    }

    private void RebuildEntries()
    {
        visible.Clear();
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null) return;
        foreach (CaseClueCatalog.Entry entry in CaseClueCatalog.Entries)
        {
            if (!data.HasClue(entry.id)) continue;
            bool isPerson = entry.kind.Contains("人物") || entry.kind.Contains("來源") || entry.title == "林先生" || entry.title == "陳太太";
            bool isDocument = entry.kind.Contains("證物") || entry.kind.Contains("紀錄");
            bool isTimePlace = !isPerson && !isDocument;
            if (activeTab == 0 || (activeTab == 1 && isPerson) ||
                (activeTab == 2 && isTimePlace) || (activeTab == 3 && isDocument))
                visible.Add(entry);
        }
    }

    private void RenderPage()
    {
        if (notebookPagesText == null) return;
        int perPage = Mathf.Max(1, visibleEntriesPerPage);
        int pages = Mathf.Max(1, Mathf.CeilToInt((float)visible.Count / perPage));
        currentPage = Mathf.Clamp(currentPage, 0, pages - 1);
        InvestigationDataManager data = InvestigationDataManager.Instance;
        StringBuilder text = new StringBuilder();
        string[] tabNames = { "全部", "人物", "時間與地點", "證物與文件" };
        text.Append("<color=#84705B>案件 001   /   ").Append(tabNames[Mathf.Clamp(activeTab,0,3)]).Append("</color>\n");
        if (visible.Count == 0)
            text.Append("\n尚無紀錄。\n訪談結束後，點桌上電腦閱讀紀錄，點橘色底線記下調查詞。\n");
        for (int i = currentPage * perPage; i < Mathf.Min(visible.Count, (currentPage + 1) * perPage); i++)
        {
            CaseClueCatalog.Entry e = visible[i];
            // 點擊筆記內容會把此線索送去電腦查詢，無須背誦關鍵字。
            text.Append("\n<link=\"").Append(e.id).Append("\"><color=#80562E><u><b>")
                .Append(e.title).Append("</b></u></color></link> <size=70%><color=#A17C54>⌕</color></size>\n");
            text.Append("<size=74%><color=#786D60>")
                .Append(e.day).Append("  ·  ").Append(e.kind).Append("  ·  ")
                .Append(data == null ? "來源未載入" : data.GetClueSource(e.id))
                .Append("</color></size>\n");
            text.Append("<size=80%>").Append(e.reminder).Append("</size>\n");
        }
        if (data != null && data.HasLead("argument_time"))
            text.Append("\n<color=#6B774A><size=75%>✓ 已記錄調查方向：確認爭吵與失蹤的時間關係</size></color>");
        notebookPagesText.text = text.ToString();
        if (pageHintText != null)
            pageHintText.text = string.Format("{0} / {1} 頁   •   已收錄 {2} 條   •   點橘字直接開啟相關紀錄", currentPage + 1, pages, visible.Count);
    }
}
