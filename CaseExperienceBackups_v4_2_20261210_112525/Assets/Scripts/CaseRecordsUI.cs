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
    private readonly List<Button> items = new List<Button>();
    private CaseVisitArchive.VisitLog selection;
    private int mode, lastClueCount=-1, lastLogCount=-1;
    private bool previouslyOpen;

    void Awake() { Instance=this; }
    void OnDestroy() { if (Instance==this) Instance=null; }
    void OnEnable()
    {
        if (searchInput != null)
        {
            searchInput.onValueChanged.RemoveListener(OnSearch);
            searchInput.onValueChanged.AddListener(OnSearch);
        }
        if (recordsRoot != null) recordsRoot.SetActive(true);
        Refresh();
        if (!previouslyOpen) { previouslyOpen=true; SetHint("這裡保存你已取得的訪談與文件。輸入姓名或關鍵字搜尋；複訪後可以比較前後紀錄。"); }
    }
    void OnDisable() { if (searchInput != null) searchInput.onValueChanged.RemoveListener(OnSearch); }
    void Update()
    {
        if (Time.frameCount % 15 != 0) return;
        int logCount=CaseVisitArchive.Logs.Count, clueCount=OwnedExhibits();
        if (logCount != lastLogCount || clueCount != lastClueCount) Refresh();
    }

    public void ShowRecords() { mode=0; ClearSelection(); Refresh(); CaseExperienceAudio.TryPlay("click"); }
    public void ShowExhibits() { mode=1; ClearSelection(); Refresh(); CaseExperienceAudio.TryPlay("click"); }
    public void SelectFromNotebook(string clueId)
    {
        CaseClueCatalog.Entry entry=CaseClueCatalog.Find(clueId);
        if (entry==null) return;
        mode=0;
        if (searchInput != null) searchInput.text = entry.title;
        Refresh();
        SetHint("搜尋關鍵字：「" + entry.title + "」。只會顯示已取得的紀錄。若沒有結果，可以試試較短的詞。 ");
    }
    private void OnSearch(string _) { ClearSelection(); Refresh(); }
    private string SearchTerm { get { return searchInput != null ? searchInput.text.Trim() : ""; } }
    private void ClearSelection()
    {
        selection=null;
        if (comparePanel!=null) comparePanel.SetActive(false);
        if (comparisonButton!=null) comparisonButton.gameObject.SetActive(false);
        if (documentTitleText!=null) documentTitleText.text="選取左側資料";
        if (documentBodyText!=null) documentBodyText.text="選擇一份訪談紀錄，閱讀原始內容與取得日期。";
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
        foreach (Button btn in items) if (btn!=null) Destroy(btn.gameObject);
        items.Clear();
        int shown=0;
        string word=SearchTerm;
        if (mode==0)
        {
            foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
            {
                if (!log.completed) continue;
                if (word.Length>0 && !log.person.Contains(word) && !log.day.Contains(word) && !log.PlainText.Contains(word)) continue;
                shown++;
                CaseVisitArchive.VisitLog captured=log;
                CreateRow((log.viewed ? "" : "● ") + log.person + "｜" + log.day + "\n<size=70%><color=#C6B9A7>訪談筆錄  ·  已取得</color></size>",()=>OpenLog(captured));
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
        if (recordsTab!=null) recordsTab.image.color=mode==0?new Color32(173,128,74,255):new Color32(79,93,99,255);
        if (exhibitsTab!=null) exhibitsTab.image.color=mode==1?new Color32(173,128,74,255):new Color32(79,93,99,255);
    }
    private void CreateRow(string label, UnityEngine.Events.UnityAction action)
    {
        Button b=Instantiate(rowTemplate,resultContent,false);
        b.gameObject.SetActive(true);
        b.name="ArchiveResultRow";
        TMP_Text t=b.GetComponentInChildren<TMP_Text>(true);
        if (t!=null) t.text=label;
        b.onClick.AddListener(action);
        items.Add(b);
    }
    private void OpenLog(CaseVisitArchive.VisitLog log)
    {
        selection=log; log.viewed=true;
        if (comparePanel!=null) comparePanel.SetActive(false);
        if (documentTitleText!=null) documentTitleText.text=log.person+"｜"+log.day+" 訪談紀錄";
        if (documentBodyText!=null) documentBodyText.text=log.PlainText;
        int count=0;
        foreach (CaseVisitArchive.VisitLog c in CaseVisitArchive.Logs)
            if (c.completed && c.person==log.person) count++;
        if (comparisonButton!=null) comparisonButton.gameObject.SetActive(count>=2);
        SetHint(count>=2 ? "此人物已有多份訪談紀錄，可按『比較前後訪談』查看。" : "這是目前已取得的完整原始訪談紀錄。");
        CaseExperienceAudio.TryPlay("paper");
        Refresh();
    }
    public void CompareSelectedPerson()
    {
        if (selection==null) return;
        List<CaseVisitArchive.VisitLog> found=new List<CaseVisitArchive.VisitLog>();
        foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
            if (log.completed && log.person==selection.person) found.Add(log);
        if (found.Count<2) return;
        CaseVisitArchive.VisitLog a=found[found.Count-2], b=found[found.Count-1];
        a.viewed=b.viewed=true;
        if (comparePanel!=null) comparePanel.SetActive(true);
        if (compareLeftTitle!=null) compareLeftTitle.text=a.day+"｜"+a.person;
        if (compareRightTitle!=null) compareRightTitle.text=b.day+"｜"+b.person;
        if (compareLeftBody!=null) compareLeftBody.text=a.PlainText;
        if (compareRightBody!=null) compareRightBody.text=b.PlainText;
        SetHint("左右顯示的是玩家實際聽到的話，系統不會自動宣告說法真假。");
        CaseExperienceAudio.TryPlay("page");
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
    private void SetHint(string s) { if (hintText!=null) hintText.text=s; }
}
