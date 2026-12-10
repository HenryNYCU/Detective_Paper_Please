using TMPro;
using UnityEngine;
using UnityEngine.UI;

// First-use, action-verified guide. Uses a thin targeting line rather than rectangular outlines.
// No alterations to VisitData, choices, reputation or justice.
public sealed class CaseV5Guide : MonoBehaviour
{
    public CaseV5DesktopUI desktop;
    public DeskNotebookUI notebook;
    public RectTransform canvasRect, calloutRect, guideLine, arrowHead;
    public TMP_Text message, counter;
    public CanvasGroup group;
    public GameObject skipButton;
    public Button tutorialReplayButton;
    public RectTransform notebookTabTarget;
    private RectTransform target;
    private int step;
    private bool finished;
    private bool hadOpenedNote;
    private float timeToHide;
    private const int StageFiles=1,StagePeople=2,StagePerson=3,StageVisit=4,StageKeyword=5,
        StageNotebook=6,StageClose=7,StageReopen=8,StageGaagle=9,StageNoteInSearch=10,StageChoose=11,StageSearch=12,StageDone=13;
    void Awake() {Hide();}
    public void ComputerOpened(bool reopened)
    {
        if(finished)return;
        if(step==0)Show(StageFiles);
        else if(step==StageReopen)Show(StageGaagle);
    }
    public void Action(string eventId)
    {
        if(finished)return;
        switch(step)
        {
            case StageFiles:if(eventId=="files")Show(StagePeople);break;
            case StagePeople:if(eventId=="people")Show(StagePerson);break;
            case StagePerson:if(eventId=="person")Show(StageVisit);break;
            case StageVisit:if(eventId=="visit")Show(StageKeyword);break;
            case StageKeyword:if(eventId=="keyword")Show(StageNotebook);break;
            case StageClose:if(eventId=="closed")Show(StageReopen);break;
            case StageGaagle:if(eventId=="gaagle")Show(StageNoteInSearch);break;
            case StageChoose:if(eventId=="chosen")Show(StageSearch);break;
            case StageSearch:if(eventId=="search")Show(StageDone);break;
        }
    }
    public void SkipGuide() {finished=true;Hide();}
    public void Replay()
    {finished=false;hadOpenedNote=false;step=0;if(desktop!=null && desktop.gameObject.activeInHierarchy){desktop.ShowHome();Show(StageFiles);}else Hide();}
    private void Show(int stage)
    {
        step=stage;
        if(group!=null){group.alpha=1f;group.blocksRaycasts=true;}
        if(skipButton!=null)skipButton.SetActive(stage!=StageDone);
        target=null;
        switch(stage)
        {
            case StageFiles:
                Set("這台電腦可查看已取得的調查資料。\n「已取得資料」資料夾可開啟。",desktop.filesIcon);break;
            case StagePeople:
                Set("資料依類別整理。\n可開啟「人物訪談」查看已完成的訪談。",FileRow(0));break;
            case StagePerson:
                Set("人物資料夾保存不同日期的筆錄。\n可選擇一位已訪談的居民。",FileRow(0));break;
            case StageVisit:
                Set("可開啟該人物的訪談紀錄，\n回頭核對原本的說法。",FileRow(0));break;
            case StageKeyword:
                if(message!=null)message.text="訪談中橘色底線的詞語可收錄至筆記本。\n試著收錄一個你想追查的詞語。";
                target=desktop.fileDocumentBody!=null?desktop.fileDocumentBody.rectTransform:null;break;
            case StageNotebook:
                if(message!=null)message.text="關鍵字已記下來。\n下方的筆記本可拉出，查看收集的詞語。";
                target=notebookTabTarget;break;
            case StageClose:
                Set("筆記本只記錄關鍵字，不重複抄寫整段證詞。\n現在可先關閉電腦，稍後再用它搜尋。",desktop.closeComputerButton);break;
            case StageReopen:
                if(message!=null)message.text="你已經收錄了第一個詞語。\n再次開啟桌面上的電腦，就能試著搜尋它。";
                target=null;break;
            case StageGaagle:
                Set("Gaagle 可以搜尋已取得的調查資料。\n現在可開啟 Gaagle。",desktop.gaagleIcon);break;
            case StageNoteInSearch:
                if(message!=null)message.text="搜尋時也能同時拉出筆記本。\n這樣就不用記住或重新輸入關鍵字。";
                target=notebookTabTarget;break;
            case StageChoose:
                if(message!=null)message.text="筆記本上的詞語可點選，加入 Gaagle。\n試著選一個詞語。";
                target=notebook!=null&&desktop.notebook!=null&&desktop.notebook.wordButtons!=null&&desktop.notebook.wordButtons.Length>0?desktop.notebook.wordButtons[0].GetComponent<RectTransform>():null;break;
            case StageSearch:
                Set("搜尋欄已加入關鍵字。\n可先搜尋一次；日後還能選兩個詞語交叉比對。",desktop.gaagleSearchButton);break;
            case StageDone:
                target=null;
                if(message!=null)message.text="已完成一次查詢。之後可自由選取兩個詞語比較已取得的資料。";
                timeToHide=Time.unscaledTime+5f;break;
        }
        if(counter!=null)counter.text=stage==StageDone?"調查教學完成":"調查教學　"+Mathf.Min(stage,12)+" / 12";
    }
    private Button FileRow(int index)
    {return desktop!=null && desktop.fileRows!=null && desktop.fileRows.Length>index?desktop.fileRows[index]:null;}
    private void Set(string s,Button b){if(message!=null)message.text=s;target=b!=null?b.GetComponent<RectTransform>():null;}
    void LateUpdate()
    {
        if(finished || step==0) {Hide();return;}
        if(step==StageNotebook && notebook!=null && notebook.IsOpened)
        {hadOpenedNote=true;Show(StageClose);}
        if(step==StageNoteInSearch && notebook!=null && notebook.IsOpened)
            Show(StageChoose);
        if(step==StageDone && Time.unscaledTime>timeToHide)
        {finished=true;Hide();return;}
        if(group!=null)group.alpha=1f;
        if(guideLine==null || arrowHead==null || canvasRect==null)return;
        bool active=target!=null && target.gameObject.activeInHierarchy;
        guideLine.gameObject.SetActive(active);arrowHead.gameObject.SetActive(active);
        if(!active)return;
        Canvas canvas=GetComponentInParent<Canvas>();
        Camera cam=canvas!=null&&canvas.renderMode!=RenderMode.ScreenSpaceOverlay?canvas.worldCamera:null;
        Vector2 screenPoint=RectTransformUtility.WorldToScreenPoint(cam,target.TransformPoint(target.rect.center));
        Vector2 targetLocal;
        if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect,screenPoint,cam,out targetLocal))return;
        Vector2 bubbleCenter=calloutRect.anchoredPosition;
        Vector2 start=bubbleCenter+new Vector2(-235,-30);
        Vector2 middle=(start+targetLocal)*.5f;
        Vector2 delta=targetLocal-start;
        guideLine.anchoredPosition=middle;
        guideLine.sizeDelta=new Vector2(delta.magnitude,3f);
        guideLine.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
        arrowHead.anchoredPosition=targetLocal;
        arrowHead.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg+45f);
    }
    private void Hide()
    {
        if(group!=null){group.alpha=0f;group.blocksRaycasts=false;}
        if(guideLine!=null)guideLine.gameObject.SetActive(false);
        if(arrowHead!=null)arrowHead.gameObject.SetActive(false);
    }
}
