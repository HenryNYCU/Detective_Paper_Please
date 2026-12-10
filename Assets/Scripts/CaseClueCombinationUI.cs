using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Visual reasoning desk. It never calls AddClue, UnlockLead or SetFlag.
// Every suggestion is explicitly a question; the original story supplies the answer.
public sealed class CaseClueCombinationUI : MonoBehaviour
{
    public CaseRecordsUI records;
    public GameObject trayRoot;
    public TMP_Text selectedSummary;
    public TMP_Text paletteCaption;
    public Button[] wordButtons;
    public Button[] selectedButtons;
    public Button analyzeButton;
    public Button clearButton;
    public Button previousButton, nextButton;

    private readonly List<string> selectedIds = new List<string>();
    private readonly List<CaseClueCatalog.Entry> available = new List<CaseClueCatalog.Entry>();
    private int palettePage;
    private int lastSignature = int.MinValue;
    public int SelectedCount { get { return selectedIds.Count; } }
    public IList<string> SelectedIds { get { return selectedIds.AsReadOnly(); } }

    private void OnEnable() { UpdatePalette(true); }
    private void Update()
    {
        if (Time.frameCount % 18 != 0) return;
        UpdatePalette(false);
    }
    public void SetVisible(bool show)
    {
        if (trayRoot != null && trayRoot.activeSelf != show) trayRoot.SetActive(show);
        if (show) UpdatePalette(true);
    }

    private void UpdatePalette(bool force)
    {
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null) return;
        var list = new List<CaseClueCatalog.Entry>();
        int signature = 17;
        foreach (CaseClueCatalog.Entry entry in CaseClueCatalog.Entries)
        {
            if (!data.HasClue(entry.id)) continue;
            // Only known recorded information, never hidden narrative data.
            list.Add(entry);
            unchecked { signature = signature * 31 + entry.id.GetHashCode(); }
        }
        if (!force && signature == lastSignature) return;
        lastSignature = signature;
        available.Clear();
        available.AddRange(list);
        int pageSize = wordButtons == null ? 6 : Mathf.Max(1, wordButtons.Length);
        palettePage = Mathf.Clamp(palettePage, 0, Mathf.Max(0, (available.Count - 1) / pageSize));
        Render();
    }

    public void ToggleTerm(string id)
    {
        CaseClueCatalog.Entry entry = CaseClueCatalog.Find(id);
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (entry == null || data == null || !data.HasClue(id)) return;
        int old = selectedIds.IndexOf(id);
        if (old >= 0) selectedIds.RemoveAt(old);
        else
        {
            if (selectedIds.Count >= 3)
            {
                if (records != null) records.ShowWorkHint("最多可選三項。可先取消其中一項，再加入新的調查詞。");
                return;
            }
            selectedIds.Add(id);
        }
        Render();
        if (records != null) records.OnCombinationChanged();
    }
    public void ClearTerms() { ClearTerms(true); }
    public void ClearTerms(bool notify)
    {
        selectedIds.Clear(); Render();
        if (notify && records != null) records.OnCombinationChanged();
    }
    public void PreviousPage() { palettePage = Mathf.Max(0, palettePage - 1); Render(); }
    public void NextPage()
    {
        int pageSize = wordButtons == null ? 6 : Mathf.Max(1, wordButtons.Length);
        palettePage = Mathf.Min(Mathf.Max(0,(available.Count-1)/pageSize), palettePage+1); Render();
    }

    private void Render()
    {
        if (selectedSummary != null)
            selectedSummary.text = selectedIds.Count == 0 ? "待選線索  0 / 3" : "已選線索  " + selectedIds.Count + " / 3";
        if (selectedButtons != null)
        {
            for (int i=0; i<selectedButtons.Length; i++)
            {
                Button b=selectedButtons[i]; if (b==null) continue;
                bool active=i<selectedIds.Count;
                b.gameObject.SetActive(true);
                b.interactable=active;
                TMP_Text label=b.GetComponentInChildren<TMP_Text>(true);
                if (label!=null) label.text=active ? "×  " + CaseClueCatalog.Find(selectedIds[i]).title : "+  可選詞語";
                b.onClick.RemoveAllListeners();
                if (active) { string captured=selectedIds[i]; b.onClick.AddListener(()=>ToggleTerm(captured)); }
                b.image.color = active ? new Color32(161,115,64,255) : new Color32(64,78,84,255);
            }
        }
        int size=wordButtons==null?0:wordButtons.Length;
        for (int i=0;i<size;i++)
        {
            Button b=wordButtons[i];if(b==null)continue;
            int idx=palettePage*size+i;
            bool active=idx<available.Count;
            b.gameObject.SetActive(active);
            if(!active)continue;
            CaseClueCatalog.Entry entry=available[idx];
            bool selected=selectedIds.Contains(entry.id);
            TMP_Text label=b.GetComponentInChildren<TMP_Text>(true);
            if(label!=null)label.text=(selected?"✓ ":"＋ ")+entry.title;
            b.image.color=selected?new Color32(169,125,75,255):new Color32(90,109,118,255);
            b.onClick.RemoveAllListeners();
            string clueId=entry.id;
            b.onClick.AddListener(()=>ToggleTerm(clueId));
        }
        if (paletteCaption!=null)
        {
            int pages=Mathf.Max(1, Mathf.CeilToInt(available.Count/(float)Mathf.Max(1,size)));
            paletteCaption.text="已收錄詞語 "+available.Count+" 項  ·  "+(palettePage+1)+" / "+pages+" 頁";
        }
        if (analyzeButton!=null)analyzeButton.interactable=selectedIds.Count>=2;
        if (clearButton!=null)clearButton.interactable=selectedIds.Count>0;
        if (previousButton!=null)previousButton.interactable=palettePage>0;
        if (nextButton!=null)nextButton.interactable=size>0 && (palettePage+1)*size<available.Count;
    }

    public void Analyze()
    {
        if (selectedIds.Count<2) return;
        string a=selectedIds[0], b=selectedIds[1];
        string question;
        if (Both(a,b,"police_car","night")) question="失蹤當晚出現的警車，是否還有其他目擊說法或紀錄可以核對？";
        else if (Both(a,b,"argument","night")) question="夫妻爭吵發生在失蹤前的什麼時候？有沒有其他人能確認時間？";
        else if (Both(a,b,"burning","husband")) question="林先生燒掉的東西究竟是什麼？目前是否有實物或其他證詞能驗證？";
        else if (Both(a,b,"chen_rumor","argument")) question="這段爭吵傳聞最初來自誰？不同人的轉述是否一致？";
        else if (Both(a,b,"police_car","burning")) question="警車的出現與燒毀物品是否發生在相近時間？目前有沒有足夠資料確認？";
        else
        {
            var labels=new List<string>();
            foreach(string id in selectedIds){CaseClueCatalog.Entry e=CaseClueCatalog.Find(id);if(e!=null)labels.Add(e.title);}
            question="「"+string.Join("、",labels.ToArray())+"」之間可能有什麼時間、人物或來源上的關係？目前的證詞是否足以支持這種聯想？";
        }
        if (selectedIds.Count==3)
        {
            CaseClueCatalog.Entry third=CaseClueCatalog.Find(selectedIds[2]);
            if (third!=null) question += "\n\n第三個待查詞語：「"+third.title+"」。也需要確認它與上述問題是否有關。";
        }
        var matches=new List<string>();
        foreach (CaseVisitArchive.VisitLog log in CaseVisitArchive.Logs)
        {
            if (!log.completed) continue;
            int n=0;
            foreach(string id in selectedIds)
            {
                string alias=CaseArchiveKeywords.SearchFor(id);
                if (log.PlainText.Contains(alias) || log.person.Contains(alias) ||
                    (id=="argument" && log.PlainText.Contains("爭吵")) ||
                    (id=="night" && log.PlainText.Contains("那晚")) ||
                    (id=="police_car" && log.PlainText.Contains("警車"))) n++;
            }
            if (n>0)matches.Add(log.person+"｜"+log.day+"（提及 "+n+" 項）");
        }
        StringBuilder body=new StringBuilder();
        body.Append("【待查問題】\n").Append(question)
            .Append("\n\n【已取得、可回頭核對的資料】\n");
        if (matches.Count==0) body.Append("目前沒有相符的已完成訪談。");
        else foreach (string s in matches) body.Append("・").Append(s).Append("\n");
        body.Append("\n這是調查方向，不是已證實的結論。\n不會取得新證物，也不會更動劇情旗標或公正／聲譽。");
        if (records!=null) records.ShowAnalysisResult(body.ToString());
    }
    private bool Both(string a,string b,string x,string y) { return (a==x&&b==y)||(a==y&&b==x); }
}
