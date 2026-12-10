using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// V5: A view onto records already acquired through the original VisitData story.
// NO calls to SetFlag, UnlockLead, ApplyCaseStatChange, FileCollectedClues, or story transitions.
public sealed class CaseV5DesktopUI : MonoBehaviour
{
    public GameObject desktopRoot, filesWindow, gaagleWindow, photosWindow, leadsWindow;
    public Button filesIcon, gaagleIcon, photosIcon, leadsIcon, closeComputerButton;
    public TMP_Text desktopHint, filePathText, fileTitleText, fileDocumentBody, collectionFeedback;
    public GameObject fileDocumentPane;
    public Button[] fileRows;
    public TMP_InputField gaagleInput;
    public TMP_Text gaagleCountText, gaaglePreviewText, selectedTermsLabel;
    public Button[] gaagleResults;
    public Button gaagleSearchButton, gaagleClearButton, saveLeadButton;
    public TMP_Text photosText, leadsText;
    public Button[] photoRows;
    public Image photoPreview;
    public TMP_Text photoPreviewText;
    public CaseV5NotebookUI notebook;
    public CaseV5Guide guide;
    public OfficeInteraction office;
    public CaseOpeningSequence opening;
    public CaseV5PhotoReference[] photos;

    [Serializable] public class CaseV5PhotoReference { public string clueId; public Sprite image; }
    private enum App { Home, Files, Gaagle, Photos, Leads }
    private App active=App.Home;
    private enum FileStep { Root, People, Person, Document, Documents }
    private FileStep fileStep=FileStep.Root;
    private string openedPerson="";
    private CaseVisitArchive.VisitLog openedLog;
    private readonly List<string> selectedIds=new List<string>();
    private readonly Dictionary<string,string> clickedWords=new Dictionary<string,string>();
    private readonly Dictionary<string,string> savedLeads=new Dictionary<string,string>();
    private readonly List<CaseVisitArchive.VisitLog> searchHits=new List<CaseVisitArchive.VisitLog>();
    private readonly List<string> ownedExhibits=new List<string>();
    private int resultPage;
    private int lastLogSignature=-1;
    private bool secondOpen, firstOpened;
    public bool IsGaagleOpen { get { return gameObject.activeInHierarchy && active==App.Gaagle; } }
    public int ChosenTermCount { get { return selectedIds.Count; } }
    public IList<string> ChosenIds { get { return selectedIds.AsReadOnly(); } }

    void OnEnable()
    {
        if (gaagleInput!=null){gaagleInput.onValueChanged.RemoveListener(OnTypedQuery);gaagleInput.onValueChanged.AddListener(OnTypedQuery);}
        if (!firstOpened) { firstOpened=true; secondOpen=false; } else secondOpen=true;
        ShowHome();
        if (guide!=null) guide.ComputerOpened(secondOpen);
    }
    void OnDisable(){if(gaagleInput!=null)gaagleInput.onValueChanged.RemoveListener(OnTypedQuery);}
    void Update()
    {
        if (Time.frameCount % 19 != 0) return;
        int sig=0;
        foreach(var v in CaseVisitArchive.Logs) if(v.completed)unchecked{sig=sig*31+v.visitId.GetHashCode();}
        if(sig!=lastLogSignature)
        {
            lastLogSignature=sig;
            if(active==App.Files) RefreshFiles();
            if(active==App.Gaagle && !string.IsNullOrEmpty(gaagleInput!=null?gaagleInput.text:"")) Search(false);
        }
    }
    void SetWindow(App screen)
    {
        active=screen;
        if (filesWindow!=null) filesWindow.SetActive(screen==App.Files);
        if (gaagleWindow!=null) gaagleWindow.SetActive(screen==App.Gaagle);
        if (photosWindow!=null) photosWindow.SetActive(screen==App.Photos);
        if (leadsWindow!=null) leadsWindow.SetActive(screen==App.Leads);
        if (desktopHint!=null) desktopHint.text=screen==App.Home ? "調查電腦｜檢視已取得資料、搜尋關鍵字，或查看相片與待查事項" : "";
    }
    public void ShowHome() { SetWindow(App.Home); }
    public void OpenFiles()
    {
        SetWindow(App.Files); fileStep=FileStep.Root;openedPerson="";openedLog=null;
        RefreshFiles(); if(collectionFeedback!=null)collectionFeedback.text=""; if(guide!=null)guide.Action("files");
    }
    public void OpenGaagle()
    {
        SetWindow(App.Gaagle);RefreshSelected();Search(false);
        if(guide!=null)guide.Action("gaagle");
    }
    public void OpenPhotos() { SetWindow(App.Photos);RefreshPhotos(); }
    public void OpenLeads() { SetWindow(App.Leads);RefreshLeads(); }
    public void CloseComputer()
    {
        if(notebook!=null && notebook.deskNotebook!=null && notebook.deskNotebook.IsOpened)
            notebook.deskNotebook.CloseNotebook();
        if(guide!=null)guide.Action("closed");
        if(office!=null) office.CloseComputer();
        else gameObject.SetActive(false);
    }
    public void BackFile()
    {
        if(fileStep==FileStep.Document)fileStep=FileStep.Person;
        else if(fileStep==FileStep.Person)fileStep=FileStep.People;
        else if(fileStep==FileStep.People || fileStep==FileStep.Documents)fileStep=FileStep.Root;
        else {ShowHome();return;}
        RefreshFiles();
    }
    public void FileRoot() {fileStep=FileStep.Root;RefreshFiles();}
    private void ShowFileRows(List<string> labels, List<Action> actions)
    {
        if(fileRows==null)return;
        for(int i=0;i<fileRows.Length;i++)
        {
            Button b=fileRows[i]; if(b==null)continue;
            bool on=i<labels.Count;
            b.gameObject.SetActive(on);
            if(!on)continue;
            TMP_Text t=b.GetComponentInChildren<TMP_Text>(true);
            if(t!=null)t.text=labels[i];
            b.onClick.RemoveAllListeners();
            Action captured=actions[i];
            b.onClick.AddListener(()=>captured());
        }
    }
    public void RefreshFiles()
    {
        var labels=new List<string>();var actions=new List<Action>();
        if(fileDocumentPane!=null)fileDocumentPane.SetActive(fileStep==FileStep.Document);
        if(fileStep==FileStep.Root)
        {
            if(filePathText!=null)filePathText.text="此電腦  >  已取得資料";
            labels.Add("📁  人物訪談");actions.Add(()=>{fileStep=FileStep.People;RefreshFiles();if(guide!=null)guide.Action("people");});
            labels.Add("📁  文件與證物");actions.Add(()=>{fileStep=FileStep.Documents;RefreshFiles();});
        }
        else if(fileStep==FileStep.People)
        {
            if(filePathText!=null)filePathText.text="已取得資料  >  人物訪談";
            var names=new HashSet<string>();
            foreach(var v in CaseVisitArchive.Logs) if(v.completed && !string.IsNullOrEmpty(v.person))names.Add(v.person);
            foreach(string person in names)
            {
                string name=person;
                labels.Add("📁  "+name);
                actions.Add(()=>{openedPerson=name;fileStep=FileStep.Person;RefreshFiles();if(guide!=null)guide.Action("person");});
            }
            if(names.Count==0){labels.Add("尚無完成的訪談");actions.Add(()=>{});}
        }
        else if(fileStep==FileStep.Person)
        {
            if(filePathText!=null)filePathText.text="已取得資料  >  人物訪談  >  "+openedPerson;
            foreach(var v in CaseVisitArchive.Logs)
            {
                if(!v.completed || v.person!=openedPerson)continue;
                CaseVisitArchive.VisitLog record=v;
                labels.Add("▤  "+v.day+"｜訪談紀錄"+(v.viewed?"":"   ● 新"));
                actions.Add(()=>{openedLog=record;openedLog.viewed=true;fileStep=FileStep.Document;RefreshFiles();if(guide!=null)guide.Action("visit");});
            }
        }
        else if(fileStep==FileStep.Document)
        {
            if(filePathText!=null)filePathText.text="已取得資料  >  人物訪談  >  "+openedPerson+"  >  "+(openedLog==null?"":openedLog.day);
            if(fileTitleText!=null)fileTitleText.text=openedPerson+"｜"+(openedLog==null?"":openedLog.day)+" 訪談紀錄";
            if(fileDocumentBody!=null)fileDocumentBody.text=openedLog==null?"":CaseV5Keywords.HighlightOwned(openedLog.PlainText);
        }
        else if(fileStep==FileStep.Documents)
        {
            if(filePathText!=null)filePathText.text="已取得資料  >  文件與證物";
            InvestigationDataManager d=InvestigationDataManager.Instance;
            foreach(var e in CaseClueCatalog.Entries)
            {
                if(d==null || !d.HasClue(e.id) || !(e.kind.Contains("證物")||e.kind.Contains("紀錄")))continue;
                CaseClueCatalog.Entry captured=e;
                labels.Add("▤  "+e.title);
                actions.Add(()=>{OpenPhotos();ShowPhoto(captured.id);});
            }
            if(labels.Count==0){labels.Add("目前尚無取得的文件或證物");actions.Add(()=>{});}
        }
        ShowFileRows(labels,actions);
    }
    public void ClickTranscriptKeyword(string id,string literal)
    {
        if(!CaseArchiveKeywords.IsPlainResearchNote(id))
        {
            if(InvestigationDataManager.Instance==null || !InvestigationDataManager.Instance.HasClue(id))return;
        }
        else
        {
            InvestigationDataManager d=InvestigationDataManager.Instance;
            if(d!=null)
            {
                string source=openedLog!=null?openedLog.person+"｜"+openedLog.day:"已取得訪談紀錄";
                d.AddClue(id,source);
            }
        }
        if(!string.IsNullOrEmpty(literal) && !clickedWords.ContainsKey(id))clickedWords.Add(id,literal);
        if(notebook!=null)notebook.RefreshFromArchive();
        if(fileDocumentBody!=null && openedLog!=null) fileDocumentBody.text=CaseV5Keywords.HighlightOwned(openedLog.PlainText);
        if(collectionFeedback!=null)collectionFeedback.text="✓ 已收錄到筆記本：「"+GetTermLabel(id)+"」";
        if(guide!=null)guide.Action("keyword");
    }
    public string GetTermLabel(string id)
    {
        string s;if(clickedWords.TryGetValue(id,out s))return s;
        CaseClueCatalog.Entry entry=CaseClueCatalog.Find(id);return entry==null?id:entry.title;
    }
    public void ClickNotebookKeyword(string id)
    {
        InvestigationDataManager d=InvestigationDataManager.Instance;
        if(d==null||!d.HasClue(id))return;
        if(active!=App.Gaagle)OpenGaagle();
        if(selectedIds.Contains(id))selectedIds.Remove(id);
        else if(selectedIds.Count<2)selectedIds.Add(id);
        else
        {
            if(gaaglePreviewText!=null)gaaglePreviewText.text="最多同時選取兩個關鍵字。可先取消一個詞語，再選其他詞。";
            return;
        }
        RefreshSelected();
        if(guide!=null)guide.Action("chosen");
    }
    public void ClearChosen()
    {
        selectedIds.Clear();RefreshSelected();
    }
    public void RefreshSelected()
    {
        if(selectedTermsLabel!=null)
        {
            if(selectedIds.Count==0)selectedTermsLabel.text="從筆記本選取關鍵字（最多 2 個）";
            else
            {
                var b=new StringBuilder("已選關鍵字：");
                foreach(string id in selectedIds)b.Append("  [ ").Append(GetTermLabel(id)).Append("  × ]");
                b.Append("   （在筆記本再次點選可取消）");selectedTermsLabel.text=b.ToString();
            }
        }
        if(gaagleInput!=null)
        {
            // Two terms stay selected; typing in the input deliberately switches to direct search.
            gaagleInput.SetTextWithoutNotify(selectedIds.Count>0?string.Join("  ",SelectedLabels()):"");
        }
    }
    private string[] SelectedLabels()
    { var values=new List<string>();foreach(string id in selectedIds)values.Add(GetTermLabel(id));return values.ToArray(); }
    public void OnTypedQuery(string query)
    {
        if(selectedIds.Count>0 && query!=string.Join("  ",SelectedLabels()))
            {selectedIds.Clear();RefreshSelected();if(gaagleInput!=null)gaagleInput.SetTextWithoutNotify(query);}
    }
    public void SearchClicked() {Search(true); if(guide!=null)guide.Action("search");}
    public void Search(bool mark)
    {
        if(active!=App.Gaagle)return;
        string q=gaagleInput!=null?gaagleInput.text.Trim():"";
        searchHits.Clear();resultPage=0;
        var terms=new List<string>();
        if(selectedIds.Count>0) foreach(string id in selectedIds) terms.Add(GetTermLabel(id));
        else if(q.Length>0)
        {
            // No hidden internet connection. Only records received in gameplay are indexed.
            foreach(var part in q.Split(new[]{' ','　','+','＋'},StringSplitOptions.RemoveEmptyEntries))
                if(terms.Count<2)terms.Add(part);
        }
        foreach(var log in CaseVisitArchive.Logs)
        {
            if(!log.completed)continue;
            if(terms.Count==0)continue;
            int matches=0;
            foreach(string term in terms)if(Matches(log,term))matches++;
            if(matches>0)searchHits.Add(log);
        }
        RenderResults();
        if(gaagleCountText!=null)
            gaagleCountText.text=terms.Count==0?"可直接輸入關鍵字，或從筆記本選取。":
                "搜尋已取得紀錄："+searchHits.Count+" 筆結果";
        string problem=selectedIds.Count==2?ResearchQuestion(selectedIds[0],selectedIds[1]):null;
        if(gaaglePreviewText!=null)
        {
            if(terms.Count==0)gaaglePreviewText.text="輸入單一關鍵字可以查找資料；同時開啟筆記本，可選兩個詞語交叉搜尋。";
            else if(searchHits.Count==0)gaaglePreviewText.text="目前的資料中沒有找到相符紀錄。取得新訪談後可以再查一次。";
            else gaaglePreviewText.text=problem!=null ? "待查方向："+problem+"\n可查看上方取得的資料；這尚未構成結論。" :
                 terms.Count==2 ? "可比較找到的紀錄，但目前沒有足夠依據建立特定待查方向。" :
                 "可開啟搜尋結果，核對原始說法。";
        }
        if(saveLeadButton!=null)saveLeadButton.gameObject.SetActive(problem!=null && selectedIds.Count==2);
    }
    private bool Matches(CaseVisitArchive.VisitLog log,string term)
    {
        if(string.IsNullOrEmpty(term))return false;
        if(log.PlainText.Contains(term)||log.person.Contains(term)||log.day.Contains(term))return true;
        if(term.Contains("警車") && log.PlainText.Contains("警車"))return true;
        if(term.Contains("失蹤") && (log.PlainText.Contains("那晚")||log.PlainText.Contains("失蹤")))return true;
        if(term.Contains("吵架") && log.PlainText.Contains("爭吵"))return true;
        if(term.Contains("燒") && log.PlainText.Contains("草稿"))return true;
        return false;
    }
    private void RenderResults()
    {
        int pageSize=gaagleResults==null?0:gaagleResults.Length;
        if(pageSize==0)return;
        for(int i=0;i<pageSize;i++)
        {
            Button b=gaagleResults[i];if(b==null)continue;
            int idx=resultPage*pageSize+i;
            bool visible=idx<searchHits.Count;b.gameObject.SetActive(visible);
            if(!visible)continue;
            CaseVisitArchive.VisitLog log=searchHits[idx];
            TMP_Text t=b.GetComponentInChildren<TMP_Text>(true);
            if(t!=null)t.text="<color=#4772A1>"+log.person+"｜"+log.day+" 訪談紀錄</color>\n<size=72%><color=#626C76>警方檔案／已取得訪談　·　可開啟查看原文</color></size>";
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(()=>OpenSearchLog(log));
        }
    }
    private void OpenSearchLog(CaseVisitArchive.VisitLog log)
    {
        openedLog=log;openedPerson=log.person;fileStep=FileStep.Document;
        SetWindow(App.Files);RefreshFiles();log.viewed=true;
    }
    private static bool Both(string a,string b,string x,string y){return (a==x&&b==y)||(a==y&&b==x);}
    private string ResearchQuestion(string a,string b)
    {
        if(Both(a,b,"police_car","night"))return "失蹤那晚出現在診所附近的警車，當時在執行什麼勤務？";
        if(Both(a,b,"argument","night"))return "夫妻爭吵的時間與失蹤時間是否吻合？";
        if(Both(a,b,"husband","burning"))return "林先生燒掉的東西究竟是什麼？是否有其他說法？";
        if(Both(a,b,"chen_rumor","argument"))return "這段爭吵傳聞從哪裡傳出？是否能確認原始來源？";
        return null;
    }
    public void SaveCurrentLead()
    {
        if(selectedIds.Count!=2)return;
        string a=selectedIds[0],b=selectedIds[1];string q=ResearchQuestion(a,b);
        if(q==null)return;
        string pair=string.CompareOrdinal(a,b)<0?a+"|"+b:b+"|"+a;
        savedLeads[pair]=q;
        if(gaaglePreviewText!=null)gaaglePreviewText.text="已記入待查事項："+q;
    }
    private void RefreshLeads()
    {
        if(leadsText==null)return;
        var b=new StringBuilder("待查事項\n\n");
        if(savedLeads.Count==0)b.Append("尚未記錄待查問題。\n可在 Gaagle 以兩項已取得詞語搜尋，有明確關聯時再保存。 ");
        else foreach(var x in savedLeads)b.Append("□  ").Append(x.Value).Append("\n\n");
        leadsText.text=b.ToString();
    }
    private void RefreshPhotos()
    {
        ownedExhibits.Clear();
        InvestigationDataManager d=InvestigationDataManager.Instance;
        foreach(var e in CaseClueCatalog.Entries)
            if(d!=null && d.HasClue(e.id) && (e.kind.Contains("證物")||e.kind.Contains("紀錄")))ownedExhibits.Add(e.id);
        if(photosText!=null)photosText.text=ownedExhibits.Count==0?"尚無已取得的證物照片或文件。\n日後取得的資料會顯示在此處。":"已取得資料｜"+ownedExhibits.Count+" 項";
        if(photoRows==null)return;
        for(int i=0;i<photoRows.Length;i++)
        {
            Button row=photoRows[i];if(row==null)continue;bool active=i<ownedExhibits.Count;
            row.gameObject.SetActive(active);if(!active)continue;
            string id=ownedExhibits[i];CaseClueCatalog.Entry e=CaseClueCatalog.Find(id);
            TMP_Text t=row.GetComponentInChildren<TMP_Text>(true);if(t!=null)t.text=e==null?id:e.title;
            row.onClick.RemoveAllListeners();row.onClick.AddListener(()=>ShowPhoto(id));
        }
        if(ownedExhibits.Count>0)ShowPhoto(ownedExhibits[0]);
        else {if(photoPreview!=null)photoPreview.enabled=false;if(photoPreviewText!=null)photoPreviewText.text="尚未選取資料";}
    }
    private void ShowPhoto(string id)
    {
        CaseClueCatalog.Entry e=CaseClueCatalog.Find(id);if(e==null)return;
        Sprite art=null;if(photos!=null)foreach(var p in photos)if(p!=null&&p.clueId==id){art=p.image;break;}
        if(photoPreview!=null){photoPreview.sprite=art;photoPreview.enabled=art!=null;}
        if(photoPreviewText!=null)photoPreviewText.text=e.title+"\n\n"+e.reminder+"\n\n"+(art==null?"尚未加入相片素材，可於 Inspector 替換。":"已取得影像");
    }
}
