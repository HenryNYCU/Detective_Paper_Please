using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Read-only police desk archive. It neither grants clues nor evaluates whether witnesses tell the truth.
public class CaseRecordsUI : MonoBehaviour
{
    public static CaseRecordsUI Instance { get; private set; }
    public GameObject recordsRoot;
    public TMP_InputField searchInput;
    public RectTransform resultContent;
    public Button rowTemplate;
    public TMP_Text listCountText, documentTitleText, documentBodyText, hintText;
    public Button comparisonButton;
    public GameObject comparePanel;
    public TMP_Text compareLeftTitle, compareRightTitle, compareLeftBody, compareRightBody;
    public Button recordsTab, exhibitsTab;
    // Combines known research terms without changing narrative flags or E1-E6.
    public CaseClueCombinationUI combinations;
    private readonly List<Button> items = new List<Button>();
    private readonly Stack<Button> recycledRows = new Stack<Button>();
    private CaseVisitArchive.VisitLog selection;
    private int mode, lastClueCount=-1, lastLogCount=-1;
    private bool previouslyOpen;
    private bool suppressInput;
    public static bool DidNotebookSearch { get; private set; }
    public bool IsArchiveVisible { get { return recordsRoot!=null && recordsRoot.activeInHierarchy; } }

    void Awake() { Instance=this; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetTutorialFlag() { DidNotebookSearch=false; }
    void OnDestroy() { if (Instance==this) Instance=null; }
    void OnEnable()
    {
        if (searchInput != null)
        {
            searchInput.onValueChanged.RemoveListener(OnSearch);
            searchInput.onValueChanged.AddListener(OnSearch);
        }
        ClearSelection();
        Refresh();
        if (!previouslyOpen)
        {
            previouslyOpen=true;
            SetHint("從下方已收錄詞語選兩項，分析待查方向；或選左側訪談核對原話。");
        }
    }
    void OnDisable() { if (searchInput != null) searchInput.onValueChanged.RemoveListener(OnSearch); }
    void Update()
    {
        if (Time.frameCount % 15 != 0) return;
        int logCount=CaseVisitArchive.Logs.Count, clueCount=OwnedExhibits();
        if (logCount != lastLogCount || clueCount != lastClueCount) Refresh();
    }

    public void ShowRecords() { mode=0; ClearSelection(); Refresh(); SetHint("可閱讀左側訪談，也可從下方選兩到三項已收錄詞語，按「分析關聯」。"); }
    public void ShowExhibits() { mode=1; ClearSelection(); Refresh(); SetHint("這裡只顯示劇情中確實取得的物品與正式文件。閱讀不等於夜晚歸檔。"); }
    // Clicking an orange item in the bottom notebook takes the player to a real
    // searchable archive screen. Merely filling a hidden input was misleading.
    public void SelectFromNotebook(string clueId)
    {
        CaseClueCatalog.Entry entry=CaseClueCatalog.Find(clueId);
        if (entry==null) return;
        DidNotebookSearch=true;
        DeskNotebookUI note=Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
        if (note!=null && note.IsOpened) note.CloseNotebook();
        if (recordsRoot!=null)
        {
            Transform node=recordsRoot.transform;
            while (node!=null && node.name!="InvestigationBoardPanel")node=node.parent;
            if (node!=null)node.gameObject.SetActive(true);
        }
        if (combinations != null) combinations.ToggleTerm(clueId);
        else ApplySearch(clueId,true);
    }

    public void ClickKeyword(string clueId)
    {
        CaseClueCatalog.Entry entry=CaseClueCatalog.Find(clueId);
        if (entry==null) return;
        bool collected=false;
        // Only the six harmless *research note* IDs may be collected this way.
        // E1-E6 and any documents still require their original choices and flags.
        if (CaseArchiveKeywords.IsPlainResearchNote(clueId))
        {
            InvestigationDataManager d=InvestigationDataManager.Instance;
            if (d!=null)
            {
                string source=selection==null ? "已取得的調查紀錄" : selection.person + "｜" + selection.day;
                collected=d.AddClue(clueId,source);
                DeskNotebookUI note=Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
                if (note!=null) note.RefreshNotebook();
            }
        }
        if (combinations != null) combinations.ToggleTerm(clueId);
        else ApplySearch(clueId,false);
        if (collected && combinations == null) SetHint("已記入筆記：「"+entry.title+"」。左側列出相符紀錄；之後也能從底部筆記直接搜尋。");
    }

    private void ApplySearch(string clueId,bool fromNotebook)
    {
        mode=0;
        string term=CaseArchiveKeywords.SearchFor(clueId);
        if (searchInput!=null) searchInput.SetTextWithoutNotify(term);
        ClearSelection();
        Refresh();
        int count=MatchingLogCount(term);
        SetHint((fromNotebook ? "從筆記查詢「" : "搜尋「") + term +
            "」：找到 " + count + " 份已取得的訪談。" +
            (count<=1 ? " 目前只有一份，後續取得新證詞再來比對。" : " 點左側紀錄閱讀，再比較不同來源。"));
    }

    // Called whenever a term is added, deselected or cleared in the investigation tray.
    public void OnCombinationChanged()
    {
        mode=0;
        if (searchInput!=null) searchInput.SetTextWithoutNotify("");
        ClearSelection();
        Refresh();
        if (combinations!=null) SetHint(combinations.SelectedCount<2 ?
            "已選調查詞語。再選一項即可分析關聯；不會自動取得證物。" :
            "調查詞語已累積，可按「分析關聯」形成待查問題；左側顯示各詞相關紀錄。");
    }

    public int CountCombinationLogs()
    {
        int n=0;
        foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
            if (log.completed && MatchesCurrentLog(log)) n++;
        return n;
    }

    private int MatchingLogCount(string term)
    {
        int n=0;
        foreach (CaseVisitArchive.VisitLog l in CaseVisitArchive.Logs)
            if (l.completed && MatchLog(l,term)) n++;
        return n;
    }
    private bool MatchLog(CaseVisitArchive.VisitLog log,string term)
    {
        if (string.IsNullOrEmpty(term)) return true;
        if (log.person.Contains(term) || log.day.Contains(term) || log.PlainText.Contains(term))return true;
        // Equivalent ways that the *already recorded* witnesses refer to a subject.
        if (term=="吵架" && log.PlainText.Contains("爭吵"))return true;
        if (term=="燒" && log.PlainText.Contains("草稿"))return true;
        if (term=="失蹤" && log.PlainText.Contains("那晚"))return true;
        if (term=="代班" && log.PlainText.Contains("頂班"))return true;
        return false;
    }
    private void OnSearch(string _)
    {
        if (suppressInput)return;
        if (combinations!=null && combinations.SelectedCount>0) combinations.ClearTerms(false);
        mode=0; ClearSelection();Refresh();
        SetHint("這是單字搜尋。若想組合線索，改點下方已收錄的詞語，可以同時保留兩到三項。");
    }
    private string SearchTerm { get { return searchInput != null ? searchInput.text.Trim() : ""; } }
    private bool MatchesCurrentLog(CaseVisitArchive.VisitLog log)
    {
        if (combinations!=null && combinations.SelectedCount>0 && mode==0)
        {
            foreach (string id in combinations.SelectedIds)
                if (MatchLog(log,CaseArchiveKeywords.SearchFor(id))) return true;
            return false;
        }
        return MatchLog(log,SearchTerm);
    }

    private int MatchingTermCount(CaseVisitArchive.VisitLog log)
    {
        if (combinations==null || combinations.SelectedCount==0) return 0;
        int n=0;
        foreach (string id in combinations.SelectedIds)
            if (MatchLog(log,CaseArchiveKeywords.SearchFor(id))) n++;
        return n;
    }

    private void ClearSelection()
    {
        selection=null;
        if (comparePanel!=null) comparePanel.SetActive(false);
        if (comparisonButton!=null) comparisonButton.gameObject.SetActive(false);
        if (documentTitleText!=null) documentTitleText.text="選取左側資料";
        if (documentBodyText!=null) documentBodyText.text="從下方選兩到三項已收錄詞語，再按「分析關聯」。\n\n左側可查看已完成訪談；右側原話中橘色詞語也可收進筆記。";
    }
    private int OwnedExhibits()
    {
        InvestigationDataManager d=InvestigationDataManager.Instance;
        if (d==null) return 0;
        int n=0;
        foreach (CaseClueCatalog.Entry e in CaseClueCatalog.Entries)
            if (IsExhibit(e) && d.HasClue(e.id)) n++;
        return n;
    }
    private bool IsExhibit(CaseClueCatalog.Entry e)
    { return e.kind.Contains("證物") || e.kind.Contains("紀錄"); }
    private void Refresh()
    {
        lastLogCount=CaseVisitArchive.Logs.Count;
        lastClueCount=OwnedExhibits();
        if (resultContent==null || rowTemplate==null) return;
        // Reuse result rows. Destroy/Instantiate each search caused unnecessary
        // allocations and momentary duplicates before end-of-frame destruction.
        foreach (Button btn in items)
        {
            if (btn==null) continue;
            btn.onClick.RemoveAllListeners();
            btn.gameObject.SetActive(false);
            recycledRows.Push(btn);
        }
        items.Clear();
        int shown=0;
        string word=SearchTerm;
        if (mode==0)
        {
            foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
            {
                if (!log.completed) continue;
                if (!MatchesCurrentLog(log)) continue;
                shown++;
                CaseVisitArchive.VisitLog captured=log;
                string relevance=(combinations!=null && combinations.SelectedCount>0) ?
                    "符合 "+MatchingTermCount(log)+" / "+combinations.SelectedCount+" 項詞語" : "訪談筆錄  ·  已取得";
                CreateRow((log.viewed ? "" : "● ") + log.person + "｜" + log.day + "\n<size=70%><color=#C6B9A7>"+relevance+"</color></size>",()=>OpenLog(captured));
            }
        }
        else
        {
            InvestigationDataManager d=InvestigationDataManager.Instance;
            foreach (CaseClueCatalog.Entry entry in CaseClueCatalog.Entries)
            {
                if (d==null || !d.HasClue(entry.id) || !IsExhibit(entry)) continue;
                if (word.Length>0 && !entry.title.Contains(word) && !entry.reminder.Contains(word) && !entry.kind.Contains(word)) continue;
                shown++;
                CaseClueCatalog.Entry captured=entry;
                CreateRow(entry.title + "\n<size=70%><color=#C6B9A7>"+entry.day+" · "+entry.kind+"</color></size>",()=>OpenExhibit(captured));
            }
        }
        if (listCountText!=null) listCountText.text=shown==0?"尚無符合的已取得資料":"找到 "+shown+" 份紀錄";
        if (combinations!=null) combinations.SetVisible(mode==0);
        if (recordsTab!=null) recordsTab.image.color=mode==0?new Color32(173,128,74,255):new Color32(79,93,99,255);
        if (exhibitsTab!=null) exhibitsTab.image.color=mode==1?new Color32(173,128,74,255):new Color32(79,93,99,255);
    }
    private void CreateRow(string label, UnityEngine.Events.UnityAction action)
    {
        Button b = recycledRows.Count>0 ? recycledRows.Pop() : Instantiate(rowTemplate,resultContent,false);
        b.gameObject.SetActive(true);
        b.transform.SetAsLastSibling();
        b.name="ArchiveResultRow";
        TMP_Text t=b.GetComponentInChildren<TMP_Text>(true);
        if (t!=null) t.text=label;
        b.onClick.RemoveAllListeners();
        b.onClick.AddListener(action);
        items.Add(b);
    }
    private void OpenLog(CaseVisitArchive.VisitLog log)
    {
        selection=log; log.viewed=true;
        if (comparePanel!=null) comparePanel.SetActive(false);
        if (documentTitleText!=null) documentTitleText.text=log.person+"｜"+log.day+" 訪談紀錄";
        if (documentBodyText!=null) documentBodyText.text=CaseArchiveKeywords.Highlight(log.PlainText);
        int count=0;
        foreach (CaseVisitArchive.VisitLog c in CaseVisitArchive.Logs)
            if (c.completed && c.person==log.person) count++;
        bool canComparePerson=count>=2;
        bool canCompareCombination=combinations!=null && combinations.SelectedCount>0 && CountCombinationLogs()>=2;
        bool canCompareSearch=SearchTerm.Length>0 && MatchingLogCount(SearchTerm)>=2;
        if (comparisonButton!=null)
        {
            comparisonButton.gameObject.SetActive(canComparePerson || canCompareSearch || canCompareCombination);
            TMP_Text buttonLabel=comparisonButton.GetComponentInChildren<TMP_Text>(true);
            if (buttonLabel!=null)buttonLabel.text=canCompareCombination || canCompareSearch ? "比較相關訪談" : "比較前後訪談";
        }
        SetHint(canCompareCombination ? "已找到兩份以上相關訪談。可按『比較相關訪談』對照角色原話。" :
            canCompareSearch ? "找到其他人或其他日期的相關紀錄！按『比較』閱讀兩份原話。" :
            canComparePerson ? "此人物有多份訪談：按『比較』查看前後說法。" :
            "點右側橘色底線搜尋；常用詞也會記入筆記；後續新證詞也會在這裡出現。");
        Refresh();
    }
    public void CompareSelectedPerson()
    {
        if (selection==null) return;
        var found=new List<CaseVisitArchive.VisitLog>();
        string word=SearchTerm;
        if (combinations!=null && combinations.SelectedCount>0)
        {
            foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
                if (log.completed && MatchesCurrentLog(log))found.Add(log);
        }
        else if (word.Length>0)
        {
            foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
                if (log.completed && MatchLog(log,word))found.Add(log);
        }
        if (found.Count<2)
        {
            found.Clear();
            foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
                if (log.completed && log.person==selection.person)found.Add(log);
        }
        if (found.Count<2)return;
        CaseVisitArchive.VisitLog a=selection;
        CaseVisitArchive.VisitLog b=null;
        // Prefer a different witness so a keyword search can perform genuine
        // cross-source comparison; otherwise choose a different day of this person.
        foreach (CaseVisitArchive.VisitLog item in found)
            if (item!=a && item.person!=a.person) { b=item;break; }
        if (b==null)
            foreach (CaseVisitArchive.VisitLog item in found)
                if (item!=a) { b=item;break; }
        if (b==null)return;
        a.viewed=b.viewed=true;
        if (comparePanel!=null)comparePanel.SetActive(true);
        if (compareLeftTitle!=null)compareLeftTitle.text=a.day+"｜"+a.person;
        if (compareRightTitle!=null)compareRightTitle.text=b.day+"｜"+b.person;
        if (compareLeftBody!=null)compareLeftBody.text=CaseArchiveKeywords.Highlight(a.PlainText);
        if (compareRightBody!=null)compareRightBody.text=CaseArchiveKeywords.Highlight(b.PlainText);
        SetHint("兩份已取得的原始說法並排呈現；你可以自行找出共同之處或矛盾。");
        Refresh();
    }
    public void CloseCompare()
    {
        if (comparePanel!=null) comparePanel.SetActive(false);
    }
    private void OpenExhibit(CaseClueCatalog.Entry entry)
    {
        selection=null;
        if (comparisonButton!=null) comparisonButton.gameObject.SetActive(false);
        if (comparePanel!=null) comparePanel.SetActive(false);
        InvestigationDataManager data=InvestigationDataManager.Instance;
        if (documentTitleText!=null) documentTitleText.text=entry.title;
        if (documentBodyText!=null)
        {
            bool filed=CaseEvidenceArchive.Instance!=null && CaseEvidenceArchive.Instance.IsFiled(entry.id);
            documentBodyText.text="類別："+entry.kind+"\n取得日期："+entry.day+"\n來源："+(data!=null?data.GetClueSource(entry.id):"未載入")+"\n\n"+entry.reminder+"\n\n歸檔狀態："+(filed?"已於夜晚整理案件板":"尚未正式歸檔");
        }
        SetHint("查看已取得的物證或文件。閱讀資料不會觸發夜晚歸檔，也不會自動完成 E1～E6。");
        CaseExperienceAudio.TryPlay("paper");
    }
    // A UI-only hypothesis: no calls to the story or evidence managers.
    public void ShowAnalysisResult(string description)
    {
        selection=null;
        if (comparePanel!=null) comparePanel.SetActive(false);
        if (comparisonButton!=null) comparisonButton.gameObject.SetActive(false);
        if (documentTitleText!=null) documentTitleText.text="調查方向｜待查問題";
        if (documentBodyText!=null) documentBodyText.text=description;
        SetHint("這只是供玩家思考的問題；需在原劇本的訪談與調查中取得正式證據。");
    }
    public void ShowWorkHint(string text) { SetHint(text); }
    private void SetHint(string s) { if (hintText!=null) hintText.text=s; }
}
