#if UNITY_EDITOR
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One-time, reversible shared-scene integration. Never touches .asset story data.
public static class CaseV5SceneInstaller
{
    const string ScenePath="Assets/Scenes/DialoguePrototype共編.unity";
    const string Marker="CaseV5Desktop_Installed";
    static readonly Color32 Ink=new Color32(220,225,222,255), Bright=new Color32(247,241,223,255);
    static readonly Color32 Dark=new Color32(27,36,43,255), Panel=new Color32(42,56,64,255), Pale=new Color32(231,230,223,255);
    static TMP_FontAsset font;
    static CaseV5DesktopUI desk;
    static CaseV5Guide guide;

    [MenuItem("Tools/輿論與罪惡/08 安裝 V5 桌面式調查系統")]
    public static void Build()
    {
        if(EditorApplication.isPlaying){EditorUtility.DisplayDialog("請先停止 Play","退出播放模式後再更新。","好");return;}
        Scene scene=SceneManager.GetActiveScene();
        if(scene.path!=ScenePath){EditorUtility.DisplayDialog("場景不正確","請先開啟 Assets/Scenes/DialoguePrototype共編.unity。","好");return;}
        GameObject canvasObject=GameObject.Find("Canvas");
        Canvas canvas=canvasObject!=null?canvasObject.GetComponent<Canvas>():null;
        if(canvas==null){EditorUtility.DisplayDialog("缺少 Canvas","找不到共編場景的 Canvas。","好");return;}
        if(Find(canvas.transform,Marker)!=null){EditorUtility.DisplayDialog("已套用 V5","此場景已有 V5，不會重複建立。","好");return;}
        OfficeInteraction office=UnityEngine.Object.FindFirstObjectByType<OfficeInteraction>(FindObjectsInactive.Include);
        CaseRecordsUI old=UnityEngine.Object.FindFirstObjectByType<CaseRecordsUI>(FindObjectsInactive.Include);
        DeskNotebookUI notes=UnityEngine.Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
        DialogueManager dialogue=UnityEngine.Object.FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
        GameObject oldBoard=Find(canvas.transform,"InvestigationBoardPanel");
        GameObject oldComputer=Find(canvas.transform,"ComputerPanel");
        GameObject notePanel=Find(canvas.transform,"DeskNotebookPanel");
        GameObject noteHotspot=Find(canvas.transform,"NotebookDeskHotspot");
        if(office==null||old==null||notes==null||dialogue==null||oldBoard==null||oldComputer==null||notePanel==null||noteHotspot==null)
        {EditorUtility.DisplayDialog("版本或場景不符","需要已完成 v4.3 的共編場景和原本的筆記本；本工具不會自行重建故事或覆寫舊版。","好");return;}
        if(Find(canvas.transform,"CaseExperienceInvestigation_v4_3_Tag")==null)
        {EditorUtility.DisplayDialog("缺少 v4.3","先確認已完成 Tools / 07。本工具沒有修改場景。","好");return;}
        if(!EditorUtility.DisplayDialog("V5 桌面式調查系統", "這次將備份場景、保留原有劇本與 v4 工作站，新增電腦桌面、人物資料夾、Gaagle、相片、待查事項、雙詞搜尋、大型關鍵字筆記本與引導線教學。\n\n原有 VisitData、R/J、對話選項與證物取得規則均不修改。", "備份並安裝", "取消"))return;
        if(!EditorSceneManager.SaveScene(scene))return;
        string root=Directory.GetParent(Application.dataPath).FullName;
        string backup=Path.Combine(root,"CaseExperienceBackups_V5_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        string outFile=Path.Combine(backup,ScenePath);
        Directory.CreateDirectory(Path.GetDirectoryName(outFile));
        File.Copy(Path.Combine(root,ScenePath),outFile);
        PrepareSprites();
        font=old.documentBodyText!=null?old.documentBodyText.font:TMP_Settings.defaultFontAsset;

        GameObject desktop=ImagePanel("CaseV5Desktop",canvas.transform,Vector2.zero,new Vector2(1720,980),Dark);
        desk=desktop.AddComponent<CaseV5DesktopUI>();desk.desktopRoot=desktop;desk.office=office;
        desk.opening=UnityEngine.Object.FindFirstObjectByType<CaseOpeningSequence>(FindObjectsInactive.Include);
        desktop.transform.SetAsLastSibling();
        Sprite background=SpriteAt("DesktopWallpaper.png");
        Image bg=desktop.GetComponent<Image>();bg.sprite=background;bg.preserveAspect=false;bg.color=Color.white;
        ImagePanel("DesktopTint",desktop.transform,Vector2.zero,new Vector2(1720,980),new Color32(10,22,30,86)).GetComponent<Image>().raycastTarget=false;
        Text("SystemTitle",desktop.transform,"警局調查電腦　／　案件 001",new Vector2(-620,415),new Vector2(800,54),30,Bright);
        desk.closeComputerButton=Btn("CloseComputer",desktop.transform,"關閉電腦",new Vector2(730,424),new Vector2(174,49),24,new Color32(88,96,98,255));
        Link(desk.closeComputerButton,desk.CloseComputer);
        GameObject task=ImagePanel("Taskbar",desktop.transform,new Vector2(0,-454),new Vector2(1720,73),new Color32(19,28,36,247));
        Text("TaskbarLabel",task.transform,"▣　調查電腦　｜　已取得資料　｜　Gaagle　｜　案件 001",new Vector2(-390,0),new Vector2(1140,60),23,Ink);
        Text("SystemDate",task.transform,"警方內部系統",new Vector2(710,0),new Vector2(230,50),19,new Color32(182,191,190,255)).alignment=TextAlignmentOptions.Right;

        desk.filesIcon=DesktopIcon(desktop.transform,"FilesShortcut","已取得資料","FolderIcon.png",new Vector2(-710,270));Link(desk.filesIcon,desk.OpenFiles);
        desk.gaagleIcon=DesktopIcon(desktop.transform,"GaagleShortcut","Gaagle","GaagleIcon.png",new Vector2(-710,83));Link(desk.gaagleIcon,desk.OpenGaagle);
        desk.photosIcon=DesktopIcon(desktop.transform,"PhotoShortcut","相片／證物","PhotosIcon.png",new Vector2(-710,-106));Link(desk.photosIcon,desk.OpenPhotos);
        desk.leadsIcon=DesktopIcon(desktop.transform,"LeadsShortcut","待查事項","LeadsIcon.png",new Vector2(-710,-283));Link(desk.leadsIcon,desk.OpenLeads);
        desk.desktopHint=Text("DesktopHelp",desktop.transform,"",new Vector2(50,-340),new Vector2(1030,56),21,new Color32(206,212,207,255));

        desk.filesWindow=Window(desktop.transform,"FilesWindow","檔案總管　／　已取得資料");
        BuildFiles(desk.filesWindow.transform);
        desk.gaagleWindow=Window(desktop.transform,"GaagleWindow","Gaagle　／　搜尋已取得的調查紀錄");
        BuildGaagle(desk.gaagleWindow.transform);
        desk.photosWindow=Window(desktop.transform,"PhotosWindow","相片與證物");
        BuildPhotos(desk.photosWindow.transform);
        desk.leadsWindow=Window(desktop.transform,"LeadsWindow","待查事項");
        BuildLeads(desk.leadsWindow.transform);
        desk.filesWindow.SetActive(false);desk.gaagleWindow.SetActive(false);desk.photosWindow.SetActive(false);desk.leadsWindow.SetActive(false);

        SetupNotebook(notePanel,notes);
        SetupTutorial(canvas,notes,noteHotspot);
        SetupPortraits(dialogue);
        // Keep v4 for undo, but never show two independent computers at once.
        oldComputer.SetActive(false);oldBoard.SetActive(false);
        // Re-enable only the brief knock ripple; the mismatched rectangular outline stays hidden.
        GameObject door=Find(canvas.transform,"DoorInteractionHotspot");
        if(door!=null)
        {
            GameObject glow=Find(door.transform,"DoorOutlineGlow");
            if(glow!=null)glow.SetActive(false);
            GameObject knock=Find(door.transform,"KnockVisual");
            if(knock!=null)knock.SetActive(true);
        }
        office.computerPanel=desktop;
        office.investigationTutorial=null;
        GameObject oldBanner=Find(canvas.transform,"CaseGuidanceBanner");
        if(oldBanner!=null)oldBanner.SetActive(false);
        CaseUXGuide oldGuide=UnityEngine.Object.FindFirstObjectByType<CaseUXGuide>(FindObjectsInactive.Include);
        if(oldGuide!=null)oldGuide.enabled=false;
        desk.notebook=UnityEngine.Object.FindFirstObjectByType<CaseV5NotebookUI>(FindObjectsInactive.Include);
        desk.guide=guide;
        if(desk.notebook!=null)desk.notebook.desktop=desk;
        guide.desktop=desk;guide.notebook=notes;
        // Old entry point stays bound to OfficeInteraction.OpenComputer, redirected to V5.
        desktop.SetActive(false);
        GameObject mark=new GameObject(Marker,typeof(RectTransform));mark.transform.SetParent(canvas.transform,false);mark.SetActive(false);
        EditorUtility.SetDirty(office);EditorUtility.SetDirty(desk);EditorUtility.SetDirty(notes);EditorUtility.SetDirty(guide);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("V5 場景整合完成", "共編場景已備份：\n"+backup+"\n\n請進 Play 測試：Day 1 訪談→電腦桌面→人物資料夾→收錄橘色詞語→大型筆記本→再次開啟電腦→Gaagle 搜尋。\n\n原來的 v4 調查面板保留但不會再顯示。", "開始測試");
    }

    static void BuildFiles(Transform window)
    {
        desk.filePathText=Text("Breadcrumb",window,"已取得資料",new Vector2(-290,293),new Vector2(1110,48),23,Ink);
        desk.collectionFeedback=Text("NewKeywordFeedback",window,"",new Vector2(405,236),new Vector2(635,44),21,new Color32(220,194,135,255));
        Button back=Btn("BackFolder",window,"‹  返回",new Vector2(-654,300),new Vector2(150,43),21,new Color32(84,102,114,255));Link(back,desk.BackFile);
        ImagePanel("FolderListPane",window,new Vector2(-350,-46),new Vector2(675,618),new Color32(218,222,217,255));
        Text("FoldersTitle",window,"資料夾與紀錄",new Vector2(-497,233),new Vector2(290,45),24,new Color32(47,56,61,255));
        desk.fileRows=new Button[8];
        for(int i=0;i<8;i++)
            desk.fileRows[i]=Btn("FolderRow_"+i,window,"",new Vector2(-350,168-i*67),new Vector2(624,58),25,new Color32(236,237,232,255),new Color32(45,56,63,255));
        desk.fileDocumentPane=ImagePanel("OpenedDocument",window,new Vector2(378,-45),new Vector2(740,618),new Color32(244,239,222,255));
        desk.fileTitleText=Text("DocumentHeading",desk.fileDocumentPane.transform,"",new Vector2(0,264),new Vector2(665,48),28,new Color32(50,54,59,255));
        desk.fileDocumentBody=ScrollableText("DocumentTranscript",desk.fileDocumentPane.transform,new Vector2(0,-27),new Vector2(660,505),26,new Color32(60,61,58,255));
        CaseV5KeywordClick click=desk.fileDocumentBody.gameObject.AddComponent<CaseV5KeywordClick>();click.desktop=desk;
    }
    static void BuildGaagle(Transform window)
    {
        ImagePanel("BrowserPage",window,new Vector2(0,-36),new Vector2(1440,660),new Color32(238,238,234,255));
        Text("BrowserAddress",window,"‹   ›    ⟳          gaagle  /  搜尋已取得的案件資料",new Vector2(-140,292),new Vector2(1150,45),23,new Color32(55,65,72,255));
        TMP_Text logo=Text("GaagleLogo",window,"<color=#4D79B0>G</color><color=#B75E54>a</color><color=#C9A34A>a</color><color=#4D79B0>g</color><color=#659273>l</color><color=#B75E54>e</color>",new Vector2(0,204),new Vector2(620,88),70,new Color32(25,30,35,255));
        logo.alignment=TextAlignmentOptions.Center;
        desk.gaagleInput=Input("GaagleSearchBar",window,"輸入人物、時間、事件，或從筆記本選取",new Vector2(-90,109),new Vector2(970,66),27);
        desk.gaagleSearchButton=Btn("GaagleSearchButton",window,"搜尋",new Vector2(570,109),new Vector2(166,65),27,new Color32(67,105,153,255));Link(desk.gaagleSearchButton,desk.SearchClicked);
        desk.gaagleClearButton=Btn("ClearSelected",window,"取消選詞",new Vector2(610,36),new Vector2(160,44),20,new Color32(116,124,130,255));Link(desk.gaagleClearButton,desk.ClearChosen);
        desk.selectedTermsLabel=Text("SelectedWords",window,"",new Vector2(-155,36),new Vector2(980,52),22,new Color32(70,76,83,255));
        desk.gaagleCountText=Text("SearchCount",window,"",new Vector2(-245,-28),new Vector2(975,43),20,new Color32(71,80,85,255));
        desk.gaagleResults=new Button[3];
        for(int i=0;i<3;i++)
            desk.gaagleResults[i]=Btn("SearchResult_"+i,window,"",new Vector2(-225,-102-i*88),new Vector2(915,80),22,new Color32(249,249,247,255),new Color32(50,76,118,255));
        desk.gaaglePreviewText=Text("SearchExplanation",window,"",new Vector2(430,-288),new Vector2(490,125),21,new Color32(69,72,73,255));
        desk.saveLeadButton=Btn("SaveLead",window,"加入待查事項",new Vector2(560,-193),new Vector2(218,51),22,new Color32(133,101,66,255));Link(desk.saveLeadButton,desk.SaveCurrentLead);
        desk.saveLeadButton.gameObject.SetActive(false);
    }
    static void BuildPhotos(Transform window)
    {
        Text("PhotoHeading",window,"取得照片與文件後，可從這裡檢視；不會提前顯示未取得證物。",new Vector2(0,290),new Vector2(1260,45),24,Ink);
        desk.photosText=Text("PhotoCount",window,"",new Vector2(-475,210),new Vector2(590,45),23,Ink);
        desk.photoRows=new Button[6];
        for(int i=0;i<6;i++)desk.photoRows[i]=Btn("PhotoRow_"+i,window,"",new Vector2(-420,133-i*77),new Vector2(550,65),24,new Color32(230,229,221,255),new Color32(47,54,58,255));
        GameObject preview=ImagePanel("PhotoViewer",window,new Vector2(380,-28),new Vector2(720,550),new Color32(235,233,222,255));
        desk.photoPreview=ImagePanel("EvidenceImage",preview.transform,new Vector2(0,102),new Vector2(340,260),new Color32(255,255,255,255)).GetComponent<Image>();
        desk.photoPreview.preserveAspect=true;desk.photoPreview.enabled=false;
        desk.photoPreviewText=Text("PhotoDescription",preview.transform,"",new Vector2(0,-188),new Vector2(620,154),23,new Color32(50,60,65,255));
    }
    static void BuildLeads(Transform window)
    {
        desk.leadsText=ScrollableText("SavedLeadList",window,new Vector2(0,-24),new Vector2(1280,650),28,Ink);
    }
    static void SetupNotebook(GameObject oldPanel,DeskNotebookUI original)
    {
        // Keep original DeskNotebookUI open/close, animation and story access lock.
        // Hide only the previous redundant text/form layout; it stays serialized for undo.
        foreach(Transform child in oldPanel.transform)child.gameObject.SetActive(false);
        RectTransform outer=oldPanel.GetComponent<RectTransform>();
        Place(outer,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0,-324),new Vector2(1460,380));
        original.slidingPanel=outer;original.openY=-330;original.animationSeconds=.27f;
        Image oldBackground=oldPanel.GetComponent<Image>();
        if(oldBackground!=null){oldBackground.sprite=SpriteAt("ArchivePaper.png",true);oldBackground.color=new Color32(239,223,193,255);oldBackground.raycastTarget=false;}
        GameObject panel=ImagePanel("CaseV5NotebookFace",oldPanel.transform,Vector2.zero,new Vector2(1445,373),new Color32(239,229,206,255));
        CaseV5NotebookUI notebook=panel.AddComponent<CaseV5NotebookUI>();notebook.deskNotebook=original;
        notebook.heading=Text("NotebookTitle",panel.transform,"調查筆記本",new Vector2(0,152),new Vector2(1250,48),31,new Color32(69,52,38,255));
        notebook.pageText=Text("NotebookPages",panel.transform,"",new Vector2(0,-144),new Vector2(990,34),21,new Color32(100,81,66,255));
        notebook.wordButtons=new Button[8];
        for(int i=0;i<8;i++)
        {
            int col=i%4,row=i/4;
            notebook.wordButtons[i]=Btn("Keyword_"+i,panel.transform,"",new Vector2(-474+col*314,57-row*80),new Vector2(296,62),23,new Color32(236,227,205,255),new Color32(68,57,48,255));
        }
        notebook.categoryButtons=new Button[5];
        string[] names={"全部","人物","時間地點","事件","證物"};
        for(int i=0;i<5;i++)
        {
            notebook.categoryButtons[i]=Btn("NotebookCategory_"+i,panel.transform,names[i],new Vector2(-540+i*265,113),new Vector2(205,36),20,new Color32(206,194,169,255),new Color32(74,60,50,255));
        }
        Link(notebook.categoryButtons[0],notebook.ShowAll);Link(notebook.categoryButtons[1],notebook.ShowPeople);
        Link(notebook.categoryButtons[2],notebook.ShowTimePlace);Link(notebook.categoryButtons[3],notebook.ShowEvent);
        Link(notebook.categoryButtons[4],notebook.ShowDocuments);
        notebook.previousButton=Btn("NotebookPrevious",panel.transform,"‹",new Vector2(500,-145),new Vector2(70,37),22,new Color32(158,135,102,255));Link(notebook.previousButton,notebook.Previous);
        notebook.nextButton=Btn("NotebookNext",panel.transform,"›",new Vector2(580,-145),new Vector2(70,37),22,new Color32(158,135,102,255));Link(notebook.nextButton,notebook.Next);
        original.notebookPanel=oldPanel;original.notebookHotspot=Find(oldPanel.transform.parent,"NotebookDeskHotspot");
        panel.SetActive(true);
        oldPanel.SetActive(false);
    }
    static void SetupTutorial(Canvas parent, DeskNotebookUI note, GameObject noteTab)
    {
        GameObject overlay=new GameObject("CaseV5TutorialOverlay",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster),typeof(CanvasGroup));
        overlay.transform.SetParent(parent.transform,false);
        RectTransform rect=overlay.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;
        Canvas c=overlay.GetComponent<Canvas>();c.overrideSorting=true;c.sortingOrder=250;
        CanvasGroup group=overlay.GetComponent<CanvasGroup>();group.alpha=0;group.blocksRaycasts=false;
        guide=overlay.AddComponent<CaseV5Guide>();guide.canvasRect=rect;guide.group=group;
        GameObject line=ImagePanel("TutorialGuideLine",overlay.transform,Vector2.zero,new Vector2(100,3),new Color32(231,182,104,250));line.GetComponent<Image>().raycastTarget=false;
        guide.guideLine=line.GetComponent<RectTransform>();
        GameObject arrow=ImagePanel("GuideArrowTip",overlay.transform,Vector2.zero,new Vector2(14,14),new Color32(240,190,105,255));arrow.GetComponent<Image>().raycastTarget=false;
        guide.arrowHead=arrow.GetComponent<RectTransform>();
        GameObject bubble=ImagePanel("TutorialCallout",overlay.transform,new Vector2(396,366),new Vector2(636,176),new Color32(243,235,218,247));
        bubble.GetComponent<Image>().raycastTarget=false;
        guide.calloutRect=bubble.GetComponent<RectTransform>();
        guide.counter=Text("TutorialStage",bubble.transform,"調查教學",new Vector2(0,57),new Vector2(550,34),23,new Color32(131,92,49,255));
        guide.message=Text("TutorialMessage",bubble.transform,"",new Vector2(-7,-10),new Vector2(560,95),24,new Color32(53,52,49,255));
        Button skip=Btn("SkipTutorial",bubble.transform,"略過",new Vector2(270,65),new Vector2(78,37),18,new Color32(121,123,119,255));Link(skip,guide.SkipGuide);
        guide.skipButton=skip.gameObject;
        guide.notebookTabTarget=noteTab.GetComponent<RectTransform>();
        overlay.transform.SetAsLastSibling();
    }
    static void SetupPortraits(DialogueManager dialogue)
    {
        CaseV5PortraitBank bank=dialogue.gameObject.GetComponent<CaseV5PortraitBank>();
        if(bank==null)bank=dialogue.gameObject.AddComponent<CaseV5PortraitBank>();
        bank.dialogue=dialogue;
        bank.unknownResident=SpriteAt("Portraits/Unknown.png");
        bank.portraits=new CaseV5PortraitBank.PortraitEntry[4];
        string[] names={"克萊兒","謝寶","老蔡","沈醫生"};
        string[] assets={"Claire","XieBao","LaoCai","Doctor"};
        for(int i=0;i<4;i++) bank.portraits[i]=new CaseV5PortraitBank.PortraitEntry{displayName=names[i],npcId="",temporarySprite=SpriteAt("Portraits/"+assets[i]+".png")};
        EditorUtility.SetDirty(bank);
    }
    static GameObject Window(Transform parent,string name,string title)
    {
        GameObject frame=ImagePanel(name,parent,new Vector2(0,0),new Vector2(1490,812),new Color32(51,67,77,255));
        frame.GetComponent<Image>().raycastTarget=true;
        Shadow shadow=frame.AddComponent<Shadow>();shadow.effectColor=new Color(0,0,0,.55f);shadow.effectDistance=new Vector2(8,-10);
        ImagePanel("WindowTitleBar",frame.transform,new Vector2(0,369),new Vector2(1490,75),new Color32(64,78,88,255));
        Text("WindowCaption",frame.transform,title,new Vector2(-310,370),new Vector2(720,56),28,Bright);
        Button home=Btn("BackToDesktop",frame.transform,"返回桌面",new Vector2(604,369),new Vector2(202,48),22,new Color32(104,113,116,255));Link(home,desk.ShowHome);
        return frame;
    }
    static Button DesktopIcon(Transform parent,string name,string title,string spritePath,Vector2 position)
    {
        GameObject holder=ImagePanel(name,parent,position,new Vector2(184,147),new Color32(31,44,53,155));
        Button button=holder.AddComponent<Button>();button.targetGraphic=holder.GetComponent<Image>();
        GameObject icon=ImagePanel("Icon",holder.transform,new Vector2(0,21),new Vector2(79,79),Color.white);
        Image iconImage=icon.GetComponent<Image>();iconImage.sprite=SpriteAt(spritePath);iconImage.preserveAspect=true;iconImage.raycastTarget=false;
        Text("Caption",holder.transform,title,new Vector2(0,-51),new Vector2(174,43),23,Bright).alignment=TextAlignmentOptions.Center;
        return button;
    }
    static GameObject ImagePanel(string name,Transform parent,Vector2 pos,Vector2 size,Color color)
    {
        GameObject o=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));o.transform.SetParent(parent,false);
        Place(o.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),pos,size);
        Image im=o.GetComponent<Image>();im.color=color;im.raycastTarget=false;
        return o;
    }
    static TMP_Text Text(string name,Transform parent,string content,Vector2 pos,Vector2 size,int sizeFont,Color color)
    {
        GameObject o=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));o.transform.SetParent(parent,false);
        Place(o.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),pos,size);
        TextMeshProUGUI t=o.GetComponent<TextMeshProUGUI>();t.font=font;t.fontSize=sizeFont;t.text=content;
        t.color=color;t.richText=true;t.enableWordWrapping=true;t.alignment=TextAlignmentOptions.MidlineLeft;
        t.raycastTarget=false;t.margin=new Vector4(13,8,12,5);return t;
    }
    static Button Btn(string name,Transform parent,string title,Vector2 pos,Vector2 size,int sizeFont,Color color,Color? textColor=null)
    {
        GameObject o=ImagePanel(name,parent,pos,size,color);
        Image im=o.GetComponent<Image>();im.raycastTarget=true;
        Button b=o.AddComponent<Button>();b.targetGraphic=im;
        ColorBlock cb=b.colors;cb.normalColor=Color.white;cb.highlightedColor=new Color(.9f,.93f,1f,1);cb.pressedColor=new Color(.72f,.79f,.82f,1);b.colors=cb;
        TMP_Text t=Text("Label",o.transform,title,Vector2.zero,size-new Vector2(14,10),sizeFont,textColor??Bright);
        t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;
        return b;
    }
    static TMP_InputField Input(string name,Transform parent,string placeholder,Vector2 pos,Vector2 size,int sizeFont)
    {
        GameObject baseObj=ImagePanel(name,parent,pos,size,new Color32(251,250,245,255));
        baseObj.GetComponent<Image>().raycastTarget=true;
        TMP_InputField input=baseObj.AddComponent<TMP_InputField>();
        TMP_Text typing=Text("SearchText",baseObj.transform,"",new Vector2(0,0),size-new Vector2(36,12),sizeFont,new Color32(42,51,60,255));
        typing.raycastTarget=true;
        TMP_Text ghost=Text("Placeholder",baseObj.transform,placeholder,new Vector2(0,0),size-new Vector2(36,12),sizeFont,new Color32(137,141,145,255));
        input.textComponent=typing as TextMeshProUGUI;input.placeholder=ghost as Graphic;input.lineType=TMP_InputField.LineType.SingleLine;
        input.contentType=TMP_InputField.ContentType.Standard;
        return input;
    }
    static TMP_Text ScrollableText(string name,Transform parent,Vector2 pos,Vector2 size,int fontSize,Color color)
    {
        GameObject viewport=ImagePanel(name+"ScrollViewport",parent,pos,size,new Color32(0,0,0,0));
        viewport.GetComponent<Image>().raycastTarget=true;
        viewport.AddComponent<RectMask2D>();
        ScrollRect scroll=viewport.AddComponent<ScrollRect>();
        scroll.horizontal=false;scroll.vertical=true;scroll.scrollSensitivity=32;
        GameObject text=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI),typeof(ContentSizeFitter));
        text.transform.SetParent(viewport.transform,false);
        RectTransform r=text.GetComponent<RectTransform>();
        r.anchorMin=new Vector2(0,1);r.anchorMax=new Vector2(1,1);r.pivot=new Vector2(.5f,1);
        r.anchoredPosition=Vector2.zero;r.sizeDelta=new Vector2(-22,0);
        TextMeshProUGUI words=text.GetComponent<TextMeshProUGUI>();
        words.font=font;words.fontSize=fontSize;words.color=color;words.text="";words.richText=true;
        words.enableWordWrapping=true;words.alignment=TextAlignmentOptions.TopLeft;words.margin=new Vector4(15,15,15,30);words.raycastTarget=true;
        ContentSizeFitter fitter=text.GetComponent<ContentSizeFitter>();fitter.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        scroll.content=r;scroll.viewport=viewport.GetComponent<RectTransform>();
        return words;
    }
    static void PrepareSprites()
    {
        string[] files={"DesktopWallpaper.png","FolderIcon.png","GaagleIcon.png","PhotosIcon.png","LeadsIcon.png",
            "Portraits/Claire.png","Portraits/XieBao.png","Portraits/LaoCai.png","Portraits/Doctor.png","Portraits/Unknown.png"};
        foreach(string name in files)
        {
            string path="Assets/Art/CaseV5/"+name;
            TextureImporter importer=AssetImporter.GetAtPath(path) as TextureImporter;
            if(importer==null)continue;
            if(importer.textureType==TextureImporterType.Sprite && importer.filterMode==FilterMode.Point)continue;
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.filterMode=FilterMode.Point;
            importer.mipmapEnabled=false;
            importer.alphaIsTransparency=true;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }
    static Sprite SpriteAt(string relative,bool oldAsset=false)
    {
        string path=oldAsset?"Assets/Art/CaseExperience/"+relative :"Assets/Art/CaseV5/"+relative;
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static void Link(Button b,UnityEngine.Events.UnityAction action){if(b!=null)UnityEventTools.AddPersistentListener(b.onClick,action);}
    static GameObject Find(Transform root,string name)
    {
        if(root==null)return null;
        if(root.name==name)return root.gameObject;
        foreach(Transform child in root){GameObject found=Find(child,name);if(found!=null)return found;}
        return null;
    }
    static void Place(RectTransform rt,Vector2 a,Vector2 b,Vector2 pivot,Vector2 pos,Vector2 size)
    {
        rt.anchorMin=a;rt.anchorMax=b;rt.pivot=pivot;rt.anchoredPosition=pos;rt.sizeDelta=size;rt.localScale=Vector3.one;
    }
}
#endif
