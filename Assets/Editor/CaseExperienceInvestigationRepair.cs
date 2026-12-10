#if UNITY_EDITOR
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Events;

// Scene-only UI wiring. Preserves StoryData, VisitData, scene GUIDs and all gameplay flags.
public static class CaseExperienceInvestigationRepair
{
    const string ScenePath="Assets/Scenes/DialoguePrototype共編.unity";
    const string Tag="CaseExperienceInvestigation_v4_3_Tag";

    [MenuItem("Tools/輿論與罪惡/07 整合調查工作站與修正 UI")]
    public static void Install()
    {
        if (EditorApplication.isPlaying)
        {EditorUtility.DisplayDialog("先停止 Play","請先退出 Play 模式並儲存場景。","好");return;}
        Scene scene=SceneManager.GetActiveScene();
        if (scene.path!=ScenePath)
        {EditorUtility.DisplayDialog("場景不正確","請開啟 Assets/Scenes/DialoguePrototype共編.unity。","好");return;}
        GameObject canvas=GameObject.Find("Canvas");
        if (canvas==null){EditorUtility.DisplayDialog("無法繼續","找不到 Canvas。","好");return;}
        if (Find(canvas.transform,Tag)!=null)
        {EditorUtility.DisplayDialog("已套用","此場景已安裝 v4.3。勿重複執行。","好");return;}
        GameObject board=Find(canvas.transform,"InvestigationBoardPanel");
        GameObject recordRoot=Find(canvas.transform,"CaseRecordsScreen");
        GameObject originalComputer=Find(canvas.transform,"ComputerPanel");
        GameObject opening=Find(canvas.transform,"OpeningSequencePanel");
        GameObject door=Find(canvas.transform,"DoorInteractionHotspot");
        GameObject notebook=Find(canvas.transform,"DeskNotebookPanel");
        CaseRecordsUI records=recordRoot!=null?recordRoot.GetComponent<CaseRecordsUI>():null;
        OfficeInteraction office=UnityEngine.Object.FindFirstObjectByType<OfficeInteraction>(FindObjectsInactive.Include);
        CaseArchiveModalFocus modal=recordRoot!=null?recordRoot.GetComponent<CaseArchiveModalFocus>():null;
        DeskNotebookUI note=UnityEngine.Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
        if(board==null||recordRoot==null||originalComputer==null||opening==null||door==null||records==null||office==null||modal==null||note==null)
        {EditorUtility.DisplayDialog("缺少既有介面","需先有完整 v4.2 場景。請勿重跑舊工具或強制建立第二份 UI。","好");return;}
        if (!EditorUtility.DisplayDialog("v4.3 調查工作站更新",
            "修改既有共編場景：\n・電腦直接開啟唯一的調查工作站\n・可累積 2～3 個已收錄詞語並分析待查方向\n・筆記即時更新\n・按鈕重新排版、隱藏不合門形白框\n・序章使用獨立頂層遮罩\n・新手文字改為非命令式\n\n不更動 StoryData、VisitData、R/J、E1～E6 或劇情旗標。", "備份並整合", "取消"))return;
        if (!EditorSceneManager.SaveScene(scene))return;
        string project=Directory.GetParent(Application.dataPath).FullName;
        string backup=Path.Combine(project,"CaseExperienceBackups_v4_3_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        string dest=Path.Combine(backup,ScenePath);
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        File.Copy(Path.Combine(project,ScenePath),dest,true);

        // Use a single entry point. Do not delete or overwrite the older screen in the shared scene.
        originalComputer.SetActive(false);
        office.computerPanel=board;
        // Use unruled paper: fixed horizontal rules crossed dynamic text lines.
        Image notebookBackground=notebook!=null?notebook.GetComponent<Image>():null;
        Sprite blankPaper=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/CaseExperience/ArchivePaper.png");
        if (notebookBackground!=null && blankPaper!=null)
        {notebookBackground.sprite=blankPaper;notebookBackground.type=Image.Type.Simple;notebookBackground.preserveAspect=false;notebookBackground.color=Color.white;}
        if(note.notebookPagesText!=null){note.notebookPagesText.fontSize=27;note.notebookPagesText.lineSpacing=3;}
        if(note.pageHintText!=null)note.pageHintText.fontSize=20;
        office.investigationTutorial=null;
        modal.computerPanel=originalComputer;
        modal.boardPanel=board;
        modal.notebook=note;
        GameObject oldLink=Find(originalComputer.transform,"OpenNotebookButton");
        if(oldLink!=null)oldLink.SetActive(false);
        GameObject close=Find(recordRoot.transform,"CloseCaseRecords");
        if(close!=null)
        {
            Place(close.GetComponent<RectTransform>(), new Vector2(1,1),new Vector2(1,1),new Vector2(1,1),new Vector2(-28,-28),new Vector2(200,53));
            TMP_Text t=close.GetComponentInChildren<TMP_Text>(true);if(t!=null){t.text="關閉電腦";t.fontSize=24;}
        }
        GameObject title=Find(recordRoot.transform,"RecordsTitle");
        if(title!=null) Place(title.GetComponent<RectTransform>(),new Vector2(0,1),new Vector2(0,1),new Vector2(0,1),new Vector2(40,-26),new Vector2(1040,55));
        TMP_Text heading=title==null?null:title.GetComponent<TMP_Text>();if(heading!=null)heading.text="調查工作站  /  案件 001";

        // Reallocate vertical space for a permanent, visible investigation tray.
        Place(recordRoot.GetComponent<RectTransform>(),Mid,Mid,Mid,Vector2.zero,new Vector2(1480,930));
        GameObject left=Find(recordRoot.transform,"RecordListPane");
        GameObject right=Find(recordRoot.transform,"RecordDocumentPane");
        if(left!=null)
        {
            Place(left.GetComponent<RectTransform>(),Mid,Mid,Mid,new Vector2(-355,43),new Vector2(665,600));
            Move(left.transform,"VisitArchiveTab",new Vector2(-153,258),new Vector2(285,52));
            Move(left.transform,"ExhibitArchiveTab",new Vector2(153,258),new Vector2(285,52));
            GameObject scroll=Find(left.transform,"RecordListScroll");
            if(scroll!=null)Place(scroll.GetComponent<RectTransform>(),Mid,Mid,Mid,new Vector2(0,-48),new Vector2(603,355));
        }
        if(right!=null)
        {
            Place(right.GetComponent<RectTransform>(),Mid,Mid,Mid,new Vector2(355,43),new Vector2(665,600));
            Move(right.transform,"DocumentTitle",new Vector2(-144,253),new Vector2(308,58));
            GameObject document=Find(right.transform,"RecordTextScroll");
            if(document!=null)Place(document.GetComponent<RectTransform>(),Mid,Mid,Mid,new Vector2(0,-36),new Vector2(595,427));
            GameObject compare=Find(right.transform,"CompareVisitButton");
            if(compare!=null)Move(right.transform,"CompareVisitButton",new Vector2(181,248),new Vector2(257,52));
        }
        GameObject hint=Find(recordRoot.transform,"ArchiveHelp");
        if(hint!=null)
        {
            Move(recordRoot.transform,"ArchiveHelp",new Vector2(0,-440),new Vector2(1360,25));
            TMP_Text t=hint.GetComponent<TMP_Text>();if(t!=null)t.fontSize=18;
        }
        if(records.searchInput!=null && records.searchInput.placeholder is TMP_Text)
            ((TMP_Text)records.searchInput.placeholder).text="查閱人物、地點或時間（單字搜尋）";
        if(records.documentBodyText!=null)records.documentBodyText.fontSize=28;
        if(records.documentTitleText!=null)records.documentTitleText.fontSize=29;

        GameObject tray=new GameObject("ClueCombinationTray",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        tray.transform.SetParent(recordRoot.transform,false);
        Place(tray.GetComponent<RectTransform>(),Mid,Mid,Mid,new Vector2(0,-340),new Vector2(1380,156));
        Image trayImage=tray.GetComponent<Image>();trayImage.color=new Color32(43,56,62,255);trayImage.raycastTarget=false;
        CaseClueCombinationUI combination=tray.AddComponent<CaseClueCombinationUI>();
        combination.records=records;combination.trayRoot=tray;
        TMP_FontAsset font=records.documentTitleText!=null?records.documentTitleText.font:TMP_Settings.defaultFontAsset;
        combination.selectedSummary=Text("SelectionSummary",tray.transform,"待選線索  0 / 3",new Vector2(-605,44),new Vector2(170,37),21,new Color32(236,219,187,255),font);
        combination.selectedButtons=new Button[3];
        for(int i=0;i<3;i++)
            combination.selectedButtons[i]=Button("SelectedTerm"+i,tray.transform,"+  可選詞語",new Vector2(-348+i*241,43),new Vector2(223,40),22,new Color32(64,78,84,255),font);
        combination.analyzeButton=Button("AnalyzeRelationButton",tray.transform,"分析關聯",new Vector2(570,43),new Vector2(180,44),24,new Color32(163,111,65,255),font);
        UnityEventTools.AddPersistentListener(combination.analyzeButton.onClick,combination.Analyze);
        combination.wordButtons=new Button[6];
        for(int i=0;i<6;i++)
            combination.wordButtons[i]=Button("KnownTerm"+i,tray.transform,"＋ 詞語",new Vector2(-518+i*187,-20),new Vector2(179,37),19,new Color32(90,109,118,255),font);
        combination.clearButton=Button("ClearSelectedTerms",tray.transform,"清空",new Vector2(655,-61),new Vector2(90,32),18,new Color32(81,92,98,255),font);
        UnityEventTools.AddPersistentListener(combination.clearButton.onClick,combination.ClearTerms);
        combination.paletteCaption=Text("AvailableTermCount",tray.transform,"已收錄詞語",new Vector2(-495,-63),new Vector2(420,31),18,new Color32(218,203,179,255),font);
        combination.previousButton=Button("PreviousTermsPage",tray.transform,"‹",new Vector2(540,-63),new Vector2(52,32),23,new Color32(81,92,98,255),font);
        combination.nextButton=Button("NextTermsPage",tray.transform,"›",new Vector2(602,-63),new Vector2(52,32),23,new Color32(81,92,98,255),font);
        UnityEventTools.AddPersistentListener(combination.previousButton.onClick,combination.PreviousPage);
        UnityEventTools.AddPersistentListener(combination.nextButton.onClick,combination.NextPage);
        records.combinations=combination;
        // Keep the compare overlay above the tray when invoked.
        GameObject comparePanel=records.comparePanel;
        if(comparePanel!=null)comparePanel.transform.SetAsLastSibling();

        // The door remains clickable, but a rectangular visual outline is not a door-shaped glow.
        GameObject glow=Find(door.transform,"DoorOutlineGlow");if(glow!=null)glow.SetActive(false);
        GameObject ripples=Find(door.transform,"KnockVisual");if(ripples!=null)ripples.SetActive(false);
        GameObject waiting=Find(door.transform,"DoorWaitingHint");
        if(waiting!=null)
        {
            TMP_Text t=Find(waiting.transform,"DoorWaitingText")?.GetComponent<TMP_Text>();
            if(t!=null)t.text="有人等候\n可點擊門口";
        }
        // Give the prologue an independent top-level sorting order above every other panel.
        // CanvasGroup and children (skip/dispatch buttons) remain on the existing object.
        RectTransform intro=opening.GetComponent<RectTransform>();
        intro.anchorMin=Vector2.zero;intro.anchorMax=Vector2.one;intro.pivot=Mid;
        intro.offsetMin=new Vector2(-32,-32);intro.offsetMax=new Vector2(32,32);
        Canvas introCanvas=opening.GetComponent<Canvas>();
        if(introCanvas==null)introCanvas=opening.AddComponent<Canvas>();
        introCanvas.overrideSorting=true;
        introCanvas.sortingOrder=200;
        if(opening.GetComponent<GraphicRaycaster>()==null)opening.AddComponent<GraphicRaycaster>();
        Image veil=opening.GetComponent<Image>();if(veil!=null){veil.color=new Color32(19,25,31,255);veil.raycastTarget=true;}
        // Do not inadvertently show the intro when editing the scene.
        opening.SetActive(false);
        GameObject mark=new GameObject(Tag,typeof(RectTransform));mark.transform.SetParent(canvas.transform,false);mark.SetActive(false);
        EditorUtility.SetDirty(office);EditorUtility.SetDirty(modal);EditorUtility.SetDirty(records);
        EditorUtility.SetDirty(note);EditorUtility.SetDirty(combination);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("v4.3 場景更新完成",
            "已備份至："+backup+"\n\n桌面電腦直接開啟調查工作站，收錄詞語可累積選取並分析。\n\n請按 Play 驗收，不要重跑 Tools 04～06。", "開始測試");
    }

    static readonly Vector2 Mid=new Vector2(.5f,.5f);
    static GameObject Find(Transform root,string name)
    {
        if(root==null)return null;
        if(root.name==name)return root.gameObject;
        foreach(Transform child in root) { GameObject result=Find(child,name);if(result!=null)return result; }
        return null;
    }
    static void Move(Transform root,string name,Vector2 pos,Vector2 size)
    {GameObject g=Find(root,name);if(g!=null)Place(g.GetComponent<RectTransform>(),Mid,Mid,Mid,pos,size);}
    static void Place(RectTransform rt,Vector2 amin,Vector2 amax,Vector2 pivot,Vector2 pos,Vector2 size)
    {
        if(rt==null)return;
        rt.anchorMin=amin;rt.anchorMax=amax;rt.pivot=pivot;rt.anchoredPosition=pos;
        rt.sizeDelta=size;rt.localScale=Vector3.one;
    }
    static TMP_Text Text(string name,Transform parent,string content,Vector2 pos,Vector2 size,float fontSize,Color color,TMP_FontAsset font)
    {
        GameObject o=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));
        o.transform.SetParent(parent,false);
        Place(o.GetComponent<RectTransform>(),Mid,Mid,Mid,pos,size);
        TextMeshProUGUI t=o.GetComponent<TextMeshProUGUI>();
        t.font=font;t.fontSize=fontSize;t.color=color;t.text=content;t.alignment=TextAlignmentOptions.MidlineLeft;
        t.enableWordWrapping=false;t.raycastTarget=false;
        return t;
    }
    static Button Button(string name,Transform parent,string content,Vector2 pos,Vector2 size,float fontSize,Color color,TMP_FontAsset font)
    {
        GameObject o=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(Button));
        o.transform.SetParent(parent,false);
        Place(o.GetComponent<RectTransform>(),Mid,Mid,Mid,pos,size);
        Image img=o.GetComponent<Image>();img.color=color;
        Button b=o.GetComponent<Button>();b.targetGraphic=img;
        TMP_Text label=Text("Label",o.transform,content,Vector2.zero,new Vector2(size.x-12,size.y-6),fontSize,new Color32(251,240,221,255),font);
        label.alignment=TextAlignmentOptions.Center;
        ColorBlock cb=b.colors;cb.highlightedColor=new Color(.92f,.88f,.74f,1);cb.pressedColor=new Color(.76f,.66f,.51f,1);b.colors=cb;
        return b;
    }
}
#endif
