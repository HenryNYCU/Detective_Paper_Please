#if UNITY_EDITOR
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One-time usability repair on the existing shared Scene. No new Scene or story assets.
public static class CaseExperienceUXRepair
{
    private const string ScenePath="Assets/Scenes/DialoguePrototype共編.unity";
    private const string RepairTag="CaseExperienceUX_v4_2_Tag";

    [MenuItem("Tools/輿論與罪惡/06 修正調查教學、關鍵字與靜音")]
    public static void Repair()
    {
        if (EditorApplication.isPlaying)
        { EditorUtility.DisplayDialog("請先停止 Play","請先停止執行、儲存場景，再更新介面。","好");return; }
        Scene scene=SceneManager.GetActiveScene();
        if (scene.path!=ScenePath)
        { EditorUtility.DisplayDialog("場景不正確","請先開啟 Assets/Scenes/DialoguePrototype共編.unity。","好");return; }
        GameObject canvas=GameObject.Find("Canvas");
        if (canvas==null){ EditorUtility.DisplayDialog("停止","找不到既有 Canvas。","好");return; }
        if (Find(canvas.transform,RepairTag)!=null)
        { EditorUtility.DisplayDialog("已安裝","本場景已執行過 v4.2。請勿重複套用。","好");return; }
        if (Find(canvas.transform,"CaseLayoutRepairTag")==null)
        { EditorUtility.DisplayDialog("缺少 v4.1","本次修正需要先完成 Tools / 05，才能確保版面位置正確。","好");return; }
        GameObject recordRoot=Find(canvas.transform,"CaseRecordsScreen");
        GameObject door=Find(canvas.transform,"DoorInteractionHotspot");
        GameObject notebook=Find(canvas.transform,"DeskNotebookPanel");
        GameObject tab=Find(canvas.transform,"NotebookDeskHotspot");
        CaseRecordsUI records=recordRoot==null?null:recordRoot.GetComponent<CaseRecordsUI>();
        CaseVisitorDoorController visitor=UnityEngine.Object.FindFirstObjectByType<CaseVisitorDoorController>(FindObjectsInactive.Include);
        DialogueManager dialogue=UnityEngine.Object.FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
        CaseDayFlow flow=UnityEngine.Object.FindFirstObjectByType<CaseDayFlow>(FindObjectsInactive.Include);
        CaseOpeningSequence opening=UnityEngine.Object.FindFirstObjectByType<CaseOpeningSequence>(FindObjectsInactive.Include);
        DeskNotebookUI note=UnityEngine.Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
        OfficeInteraction office=UnityEngine.Object.FindFirstObjectByType<OfficeInteraction>(FindObjectsInactive.Include);
        if (recordRoot==null||door==null||notebook==null||tab==null||records==null||visitor==null||
            dialogue==null||flow==null||opening==null||note==null||office==null||records.documentBodyText==null)
        { EditorUtility.DisplayDialog("無法更新","缺少 v4.1 的介面或控制器。請拍 Hierarchy 與 Console，勿重跑舊版工具。","好");return; }
        if (!EditorUtility.DisplayDialog("v4.2 玩家體驗更新",
            "將備份共編場景並改善：\n1. 訪談檔案內橘色關鍵字可點。\n2. 筆記本點詞直接開啟搜尋。\n3. 相同事件可比對不同來源。\n4. 簡短常駐新手提示、門口視覺標記。\n5. 停用 v4 暫代音效。\n\n不修改 VisitData、劇情旗標、R／J 或證據取得條件。",
            "備份並更新","取消"))return;
        if (!EditorSceneManager.SaveScene(scene))return;
        string root=Directory.GetParent(Application.dataPath).FullName;
        string backup=Path.Combine(root,"CaseExperienceBackups_v4_2_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        string dest=Path.Combine(backup,ScenePath);
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        File.Copy(Path.Combine(root,ScenePath),dest);

        AttachClickable(records.documentBodyText,records);
        AttachClickable(records.compareLeftBody,records);
        AttachClickable(records.compareRightBody,records);
        if (records.documentBodyText!=null)records.documentBodyText.fontSize=30;
        if (records.compareLeftBody!=null)records.compareLeftBody.fontSize=27;
        if (records.compareRightBody!=null)records.compareRightBody.fontSize=27;
        if (records.documentTitleText!=null)records.documentTitleText.fontSize=31;
        if (records.listCountText!=null)records.listCountText.fontSize=24;
        if (records.hintText!=null)
        {
            records.hintText.fontSize=24;
            records.hintText.color=new Color32(244,224,191,255);
        }
        if (records.searchInput!=null && records.searchInput.placeholder!=null)
        {
            TMP_Text placeholder=records.searchInput.placeholder as TMP_Text;
            if(placeholder!=null)placeholder.text="輸入人物、地點或調查詞，例如：警車";
        }
        // Retire v2's forced three-word matching tutorial. It conflicted with
        // the new, optional record-search workflow and obscured the controls.
        InvestigationTutorial oldTutorial=UnityEngine.Object.FindFirstObjectByType<InvestigationTutorial>(FindObjectsInactive.Include);
        if (oldTutorial!=null)
        {
            if (oldTutorial.tutorialPanel!=null)oldTutorial.tutorialPanel.SetActive(false);
            if (oldTutorial.tutorialArrow!=null)oldTutorial.tutorialArrow.gameObject.SetActive(false);
            oldTutorial.enabled=false;
        }
        InterviewEndAnimation finish=dialogue.interviewEndPanel==null?null:dialogue.interviewEndPanel.GetComponent<InterviewEndAnimation>();
        if (finish!=null)finish.investigationTutorial=null;
        office.investigationTutorial=null;
        flow.investigationTutorial=null;
        ClueNotebook original=UnityEngine.Object.FindFirstObjectByType<ClueNotebook>(FindObjectsInactive.Include);
        if(original!=null)original.investigationTutorial=null;
        InvestigationBoardUI board=UnityEngine.Object.FindFirstObjectByType<InvestigationBoardUI>(FindObjectsInactive.Include);
        if(board!=null)board.investigationTutorial=null;

        // Keep the current paper/notebook visual, but reword the old misleading hints.
        if (note.pageHintText!=null)note.pageHintText.fontSize=22;
        if (note.pullTabText!=null)note.pullTabText.fontSize=25;

        // Always visible only during the actual interactive office phase.
        GameObject banner=new GameObject("CaseGuidanceBanner",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        banner.transform.SetParent(canvas.transform,false);
        SetRect(banner.GetComponent<RectTransform>(),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-131),new Vector2(1170,72));
        Image bg=banner.GetComponent<Image>();bg.color=new Color32(32,43,50,238);bg.raycastTarget=false;
        CanvasGroup guideGroup=banner.AddComponent<CanvasGroup>();
        guideGroup.alpha=0f;guideGroup.blocksRaycasts=false;guideGroup.interactable=false;
        GameObject copy=new GameObject("GuidanceText",typeof(RectTransform),typeof(TextMeshProUGUI));
        copy.transform.SetParent(banner.transform,false);
        SetRect(copy.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(1,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        TextMeshProUGUI guideText=copy.GetComponent<TextMeshProUGUI>();
        guideText.text="";guideText.fontSize=27;guideText.enableWordWrapping=true;
        guideText.alignment=TextAlignmentOptions.Center;guideText.color=new Color32(250,238,215,255);
        guideText.margin=new Vector4(20,4,20,4);guideText.raycastTarget=false;
        guideText.font=records.documentTitleText!=null?records.documentTitleText.font:TMP_Settings.defaultFontAsset;
        CaseUXGuide guide=banner.AddComponent<CaseUXGuide>();
        guide.guideRoot=banner;guide.guideGroup=guideGroup;guide.guideText=guideText;guide.dialogue=dialogue;
        guide.dayFlow=flow;guide.opening=opening;guide.office=office;
        guide.notebook=note;guide.records=records;
        // Ensure the old large toast does not cover the new persistent guide.
        GameObject toast=Find(canvas.transform,"CaseFeedbackToast");
        if (toast!=null)
        {
            RectTransform tr=toast.GetComponent<RectTransform>();
            if (tr!=null)tr.anchoredPosition=new Vector2(tr.anchoredPosition.x,-226);
        }

        // Add an accessible visual waiting indicator; soft outline retains v4.1 art.
        GameObject wait=new GameObject("DoorWaitingHint",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(CanvasGroup));
        wait.transform.SetParent(door.transform,false);
        SetRect(wait.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-8,-60),new Vector2(225,100));
        Image wi=wait.GetComponent<Image>();wi.color=new Color32(27,36,40,226);wi.raycastTarget=false;
        GameObject waitCopy=new GameObject("DoorWaitingText",typeof(RectTransform),typeof(TextMeshProUGUI));
        waitCopy.transform.SetParent(wait.transform,false);
        SetRect(waitCopy.GetComponent<RectTransform>(),Vector2.zero,Vector2.one,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        TextMeshProUGUI waitTxt=waitCopy.GetComponent<TextMeshProUGUI>();
        waitTxt.text="有人等候\n點擊門口";waitTxt.fontSize=25;waitTxt.font=guideText.font;
        waitTxt.color=new Color32(248,234,206,255);
        waitTxt.alignment=TextAlignmentOptions.Center;waitTxt.raycastTarget=false;
        CanvasGroup wgroup=wait.GetComponent<CanvasGroup>();
        wgroup.alpha=0f;wgroup.blocksRaycasts=false;wgroup.interactable=false;
        visitor.waitingHintGroup=wgroup;
        if (visitor.doorGlowGroup!=null)visitor.doorGlowGroup.alpha=.1f;
        banner.transform.SetAsLastSibling();
        // Black curtain must remain above the banner until the opening finishes.
        GameObject intro=Find(canvas.transform,"OpeningSequencePanel");
        if (intro!=null) intro.transform.SetAsLastSibling();
        // Marker prevents accidental re-runs.
        GameObject tag=new GameObject(RepairTag,typeof(RectTransform));
        tag.transform.SetParent(canvas.transform,false);tag.SetActive(false);
        EditorUtility.SetDirty(records);EditorUtility.SetDirty(visitor);
        EditorUtility.SetDirty(guide);EditorUtility.SetDirty(flow);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("v4.2 更新完成","場景已備份到：\n"+backup+"\n\n請先 Play 測試 Day 1：點門→訪談→電腦→點橘字→筆記本→搜尋→相關筆錄。\n若 Console 出現紅字，請先停止，不要 Push。","開始測試");
    }

    static void AttachClickable(TMP_Text t,CaseRecordsUI r)
    {
        if (t==null)return;
        t.raycastTarget=true;
        t.richText=true;
        CaseArchiveKeywordClick click=t.GetComponent<CaseArchiveKeywordClick>();
        if (click==null)click=t.gameObject.AddComponent<CaseArchiveKeywordClick>();
        click.records=r;
    }
    static GameObject Find(Transform root,string name)
    {
        if(root==null)return null;
        if(root.name==name)return root.gameObject;
        foreach(Transform t in root)
        {GameObject found=Find(t,name);if(found!=null)return found;}
        return null;
    }
    static void SetRect(RectTransform rt,Vector2 min,Vector2 max,Vector2 pivot,Vector2 pos,Vector2 size)
    { rt.anchorMin=min;rt.anchorMax=max;rt.pivot=pivot;rt.anchoredPosition=pos;rt.sizeDelta=size;rt.localScale=Vector3.one; }
}
#endif
