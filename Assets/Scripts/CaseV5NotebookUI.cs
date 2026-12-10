using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// An index of words, not duplicated witness paragraphs. Uses the original story's acquired-clue state.
public sealed class CaseV5NotebookUI : MonoBehaviour
{
    public DeskNotebookUI deskNotebook;
    public CaseV5DesktopUI desktop;
    public TMP_Text heading, pageText;
    public Button[] wordButtons;
    public Button[] categoryButtons;
    public Button previousButton, nextButton;
    private readonly List<CaseClueCatalog.Entry> owned=new List<CaseClueCatalog.Entry>();
    private int page,category,signature=int.MinValue,lastSelectionSignature=int.MinValue;
    private readonly List<CaseClueCatalog.Entry> visible=new List<CaseClueCatalog.Entry>();
    public void ShowAll(){SetCategory(0);}
    public void ShowPeople(){SetCategory(1);}
    public void ShowTimePlace(){SetCategory(2);}
    public void ShowEvent(){SetCategory(3);}
    public void ShowDocuments(){SetCategory(4);}
    private void SetCategory(int value){category=value;page=0;RefreshFromArchive();}

    void OnEnable() {RefreshFromArchive();}
    void Update()
    {
        if(Time.frameCount%10!=0)return;
        int sig=GetSignature();
        if(sig!=signature)RefreshFromArchive();
        if(desktop!=null && desktop.IsGaagleOpen)
        {
            int selected=17;
            foreach(string id in desktop.ChosenIds)unchecked{selected=selected*31+id.GetHashCode();}
            if(lastSelectionSignature!=selected){lastSelectionSignature=selected;Render();}
        }
    }
    private int GetSignature()
    {
        InvestigationDataManager d=InvestigationDataManager.Instance;if(d==null)return 0;
        int s=19;foreach(var e in CaseClueCatalog.Entries)if(d.HasClue(e.id))unchecked{s=s*31+e.id.GetHashCode();}
        return s;
    }
    public void RefreshFromArchive()
    {
        owned.Clear();InvestigationDataManager d=InvestigationDataManager.Instance;
        if(d!=null)foreach(var e in CaseClueCatalog.Entries)if(d.HasClue(e.id))owned.Add(e);
        signature=GetSignature();
        visible.Clear();foreach(var e in owned) if(Include(e)) visible.Add(e);
        Render();
    }
    private bool Include(CaseClueCatalog.Entry e)
    {
        if(category==0)return true;
        bool document=e.kind.Contains("證物")||e.kind.Contains("紀錄");
        bool people=e.kind.Contains("人物")||e.kind.Contains("來源")||e.id=="husband"||e.id=="chen_rumor";
        bool time=e.kind.Contains("時間")||e.kind.Contains("目擊")||e.kind.Contains("地點")||e.id=="night";
        if(category==1)return people;
        if(category==2)return time;
        if(category==3)return !people&&!time&&!document;
        return document;
    }
    public void Previous(){page=Mathf.Max(0,page-1);Render();}
    public void Next(){page++;Render();}
    private void Render()
    {
        int per=wordButtons==null?6:Mathf.Max(1,wordButtons.Length);
        int pages=Mathf.Max(1,Mathf.CeilToInt(visible.Count/(float)per));page=Mathf.Clamp(page,0,pages-1);
        if(heading!=null)heading.text="調查筆記本　｜　已收錄關鍵字 "+owned.Count+" 項";
        if(pageText!=null)pageText.text=(page+1)+" / "+pages+" 頁　　"+(desktop!=null&&desktop.IsGaagleOpen?"可選兩個詞語加入 Gaagle 搜尋":"可從電腦資料夾收錄更多關鍵字");
        if(wordButtons!=null)
        {
            for(int i=0;i<wordButtons.Length;i++)
            {
                Button b=wordButtons[i];if(b==null)continue;
                int idx=page*per+i;bool on=idx<visible.Count;b.gameObject.SetActive(on);if(!on)continue;
                CaseClueCatalog.Entry entry=visible[idx];
                bool selected=desktop!=null && desktop.ChosenIds.Contains(entry.id);
                TMP_Text label=b.GetComponentInChildren<TMP_Text>(true);
                if(label!=null)label.text=(selected?"✓  ":"＋  ")+(desktop!=null?desktop.GetTermLabel(entry.id):entry.title);
                if(b.image!=null)b.image.color=selected?new Color32(157,108,55,255):new Color32(236,227,205,255);
                if(label!=null)label.color=selected?new Color32(255,244,225,255):new Color32(55,52,49,255);
                b.onClick.RemoveAllListeners();
                string captured=entry.id;b.onClick.AddListener(()=>{if(desktop!=null)desktop.ClickNotebookKeyword(captured);Render();});
            }
        }
        if(categoryButtons!=null)for(int i=0;i<categoryButtons.Length;i++)if(categoryButtons[i]!=null&&categoryButtons[i].image!=null)categoryButtons[i].image.color=i==category?new Color32(166,124,72,255):new Color32(206,194,169,255);
        if(previousButton!=null)previousButton.interactable=page>0;
        if(nextButton!=null)nextButton.interactable=page+1<pages;
    }
}
