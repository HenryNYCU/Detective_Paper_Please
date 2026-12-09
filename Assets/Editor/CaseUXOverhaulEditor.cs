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

// UI_REFRESH_V2：只升級現有 Scene 的 UI；不新建 Scene、不碰 VisitData 或遊戲數值。
// 給已安裝 CaseDemoPatch_SharedScene 且已完成「整合至共用場景」的使用者。
public static class CaseUXOverhaulEditor
{
    private const string ScenePath = "Assets/Scenes/DialoguePrototype共編.unity";
    private static TMP_FontAsset font;

    [MenuItem("Tools/輿論與罪惡/02 更新既有場景操作與介面")]
    public static void Upgrade()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("請先停止遊戲", "退出 Play 模式後再修改共用場景。", "好");
            return;
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            EditorUtility.DisplayDialog("場景不正確", "請先打開 Assets/Scenes/DialoguePrototype共編.unity。", "好");
            return;
        }
        GameObject canvasGO = GameObject.Find("Canvas");
        Transform rootCanvas = canvasGO != null ? canvasGO.transform : null;
        GameObject hot = rootCanvas != null ? FindGO(rootCanvas, "NotebookDeskHotspot") : null;
        GameObject notebookGO = rootCanvas != null ? FindGO(rootCanvas, "DeskNotebookPanel") : null;
        GameObject boardGO = rootCanvas != null ? FindGO(rootCanvas, "InvestigationBoardPanel") : null;
        GameObject flowGO = GameObject.Find("CaseFlowManager");
        GameObject noteManagerGO = GameObject.Find("DeskNotebookManager");
        if (canvasGO == null || hot == null || notebookGO == null || boardGO == null || flowGO == null || noteManagerGO == null)
        {
            EditorUtility.DisplayDialog("無法開始", "尚未偵測到上一版整合工具建立的物件。請檢查 Canvas / NotebookDeskHotspot / DeskNotebookPanel / InvestigationBoardPanel / CaseFlowManager。", "好");
            return;
        }
        if (FindGO(boardGO.transform, "CaseResearchScreen") != null)
        {
            EditorUtility.DisplayDialog("已更新過", "場景內已存在 CaseResearchScreen，本工具不會重複建立。", "好");
            return;
        }
        if (!EditorUtility.DisplayDialog("更新同一份共用場景", "會備份 DialoguePrototype共編.unity，並重新配置筆記本、電腦查詢、HUD、操作動畫和下一位居民按鈕。\n\n你原本的場景 GUID 與對話／劇情資料會保留。\n\n請先在 GitHub Desktop 保留你目前的修改。", "備份並更新", "取消")) return;
        if (!EditorSceneManager.SaveScene(scene)) return;
        string project = Directory.GetParent(Application.dataPath).FullName;
        string backup = Path.Combine(project, "CaseUXBackups_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        string dest = Path.Combine(backup, ScenePath);
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        File.Copy(Path.Combine(project, ScenePath), dest);
        font = FindFont();
        Transform root = canvasGO.transform;

        // 1. 從底部拉起的筆記本，並讓拉把永遠可見。
        DeskNotebookUI notebook = noteManagerGO.GetComponent<DeskNotebookUI>();
        RectTransform tab = hot.GetComponent<RectTransform>();
        Place(tab, new Vector2(.5f, 0f), new Vector2(.5f, 0f), new Vector2(.5f, 0f), new Vector2(0f, 0f), new Vector2(355f, 72f));
        Image hotImage = hot.GetComponent<Image>();
        if (hotImage != null) { hotImage.color = Hex("#49372A"); hotImage.raycastTarget = true; }
        Button tabButton = hot.GetComponent<Button>();
        if (tabButton != null)
        {
            // 舊版 Builder 已設有 OpenNotebook 的 persistent listener；必須清乾淨，否則會打開又立刻關閉。
            for (int i = tabButton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(tabButton.onClick, i);
            UnityEventTools.AddPersistentListener(tabButton.onClick, notebook.ToggleNotebook);
        }
        TMP_Text tabLabel = FindTMP(hot.transform, "NotebookHoverHint");
        if (tabLabel == null) tabLabel = MakeText("NotebookHoverHint", hot.transform, "", Vector2.zero, new Vector2(335, 62), 34, Hex("#F9EBD4"));
        PlaceCenter(tabLabel.rectTransform, Vector2.zero, new Vector2(335, 62));
        tabLabel.text = "↑ 拉出筆記本";
        tabLabel.fontSize = 34;
        tabLabel.color = Hex("#F9EBD4");
        tabLabel.raycastTarget = false;
        RectTransform sheet = notebookGO.GetComponent<RectTransform>();
        Place(sheet, new Vector2(.5f, 0f), new Vector2(.5f, 0f), new Vector2(.5f, 0f), Vector2.zero, new Vector2(1320, 610));
        Image notebookBackground = notebookGO.GetComponent<Image>();
        if (notebookBackground != null) notebookBackground.color = Hex("#544333");
        GameObject paperLeft = MakePanel("LeftPaperPage", notebookGO.transform, new Vector2(-321, 0), new Vector2(635, 590), Hex("#F2E7D2"));
        paperLeft.transform.SetAsFirstSibling();
        GameObject paperRight = MakePanel("RightPaperPage", notebookGO.transform, new Vector2(321, 0), new Vector2(635, 590), Hex("#F2E7D2"));
        paperRight.transform.SetSiblingIndex(1);
        // 舊版正文仍用同一個 TMP；不會破壞已序列化的引用。
        TMP_Text notebookTitle = FindTMP(notebookGO.transform, "NotebookTitle");
        if (notebookTitle != null)
        {
            PlaceCenter(notebookTitle.rectTransform, new Vector2(0, 254), new Vector2(1200, 56));
            notebookTitle.text = "探長的調查筆記     ｜     案件 001";
            notebookTitle.fontSize = 36;
            notebookTitle.color = Hex("#483B2F");
        }
        TMP_Text notebookText = FindTMP(notebookGO.transform, "NotebookPagesText");
        if (notebookText != null)
        {
            PlaceCenter(notebookText.rectTransform, new Vector2(0, 3), new Vector2(1165, 430));
            notebookText.fontSize = 30;
            notebookText.alignment = TextAlignmentOptions.TopLeft;
            notebookText.overflowMode = TextOverflowModes.Truncate;
            notebookText.raycastTarget = true;
            notebookText.color = Hex("#40382E");
        }
        TMP_Text pageHint = FindTMP(notebookGO.transform, "NotebookPageHint");
        if (pageHint != null)
        {
            PlaceCenter(pageHint.rectTransform, new Vector2(0, -227), new Vector2(1060, 43));
            pageHint.fontSize = 22;
            pageHint.color = Hex("#70604F");
        }
        MoveNotebookButton(notebookGO.transform, "NotebookPrevButton", new Vector2(-455, -273));
        MoveNotebookButton(notebookGO.transform, "NotebookNextButton", new Vector2(455, -273));
        MoveNotebookButton(notebookGO.transform, "NotebookCloseButton", new Vector2(0, -273));
        notebook.slidingPanel = sheet;
        notebook.pullTabText = tabLabel;
        notebook.visibleEntriesPerPage = 2;

        // 2. 電腦案情查詢：獨立於紙本筆記，取代固定兩條線索的查證畫面。
        Transform board = boardGO.transform;
        // 原本的「展開調查筆記」按鈕，改成與紙本筆記不混淆的名稱。
        GameObject openResearchButton = FindGO(root, "OpenNotebookButton");
        if (openResearchButton != null)
        {
            TMP_Text openResearchLabel = openResearchButton.GetComponentInChildren<TMP_Text>(true);
            if (openResearchLabel != null) openResearchLabel.text = "開啟案件查詢";
        }
        Image boardImage = boardGO.GetComponent<Image>();
        if (boardImage != null) boardImage.color = Hex("#1E2C37");
        RectTransform boardRect = boardGO.GetComponent<RectTransform>();
        PlaceCenter(boardRect, Vector2.zero, new Vector2(1510, 910));
        GameObject screen = MakePanel("CaseResearchScreen", board, Vector2.zero, new Vector2(1460, 885), Hex("#243544"));
        screen.transform.SetAsLastSibling();
        TMP_Text title = MakeText("ResearchTitle", screen.transform, "警局資料終端機  /  案件 001", new Vector2(-280, 387), new Vector2(800, 66), 37, Hex("#F5ECDC"));
        title.alignment = TextAlignmentOptions.Left;
        CaseResearchUI research = boardGO.AddComponent<CaseResearchUI>();
        research.researchRoot = screen;
        research.oldCluePanel = FindGO(board,"KeywordMapPanel");
        research.oldQueryPanel = FindGO(board,"KeywordSearchPanel");
        Button closeResearch = MakeButton("CloseResearchButton", screen.transform, "返回逐字稿", new Vector2(574, 389), new Vector2(230, 63), Hex("#655241"), 27);
        InvestigationBoardUI boardUI = FindObject<InvestigationBoardUI>();
        if (boardUI != null) UnityEventTools.AddPersistentListener(closeResearch.onClick, boardUI.CloseBoard);
        // 左側搜尋窗
        GameObject searchPanel = MakePanel("ResearchSearchPane", screen.transform, new Vector2(-346, -20), new Vector2(665, 700), Hex("#304652"));
        MakeText("SearchTitle", searchPanel.transform, "搜尋已取得的證詞與證物", new Vector2(0, 297), new Vector2(615, 55), 31, Hex("#F6EFE0"));
        TMP_InputField input = MakeSearchInput(searchPanel.transform, new Vector2(0, 232), new Vector2(610, 58));
        research.searchInput = input;
        research.countText = MakeText("SearchCount", searchPanel.transform, "", new Vector2(0, 172), new Vector2(610, 44), 26, Hex("#D9C8AD"));
        GameObject viewport = MakePanel("SearchViewport", searchPanel.transform, new Vector2(0,-83), new Vector2(606, 440), Hex("#233744"));
        viewport.AddComponent<RectMask2D>();
        GameObject content = new GameObject("SearchResultContent", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0,1); contentRect.anchorMax = new Vector2(1,1);
        contentRect.pivot = new Vector2(.5f,1); contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0,0);
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(8,8,10,10);
        layout.spacing = 8;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        ScrollRect scroll = viewport.AddComponent<ScrollRect>();
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = contentRect;
        scroll.horizontal = false; scroll.vertical = true; scroll.movementType = ScrollRect.MovementType.Clamped;
        GameObject templateGO = MakePanel("ClueResultTemplate", content.transform, Vector2.zero, new Vector2(580, 89), Hex("#405763"));
        LayoutElement templateLayout = templateGO.AddComponent<LayoutElement>();
        templateLayout.preferredHeight = 89;
        Button template = templateGO.AddComponent<Button>();
        template.targetGraphic = templateGO.GetComponent<Image>();
        TMP_Text templateLabel = MakeText("Label", templateGO.transform, "", Vector2.zero, new Vector2(530,82), 30, Hex("#FFFFFF"));
        templateLabel.alignment = TextAlignmentOptions.MidlineLeft;
        templateGO.SetActive(false);
        research.searchResultContent = contentRect;
        research.resultTemplate = template;
        // 右側問題查證窗
        GameObject problemPanel = MakePanel("ResearchProblemPane", screen.transform, new Vector2(346,-20), new Vector2(665, 700), Hex("#304652"));
        MakeText("ProblemHeader", problemPanel.transform, "案件問題  /  不用猜關鍵字組合", new Vector2(0, 298), new Vector2(618, 46), 27, Hex("#F4E5CE"));
        research.questionButtons = new Button[4];
        research.questionButtonLabels = new TMP_Text[4];
        for (int i=0; i<4; i++)
        {
            Button btn = MakeButton("QuestionButton"+i, problemPanel.transform, "", new Vector2(0,239-i*54), new Vector2(616,49), Hex("#405663"), 27);
            research.questionButtons[i]=btn;
            research.questionButtonLabels[i]=btn.GetComponentInChildren<TMP_Text>();
        }
        UnityEventTools.AddPersistentListener(research.questionButtons[0].onClick, research.ChooseQuestion0);
        UnityEventTools.AddPersistentListener(research.questionButtons[1].onClick, research.ChooseQuestion1);
        UnityEventTools.AddPersistentListener(research.questionButtons[2].onClick, research.ChooseQuestion2);
        UnityEventTools.AddPersistentListener(research.questionButtons[3].onClick, research.ChooseQuestion3);
        research.problemTitleText=MakeText("ProblemTitle",problemPanel.transform,"",new Vector2(0,-10),new Vector2(616,44),24,Hex("#F5DFC0"));
        research.selectedEvidenceText=MakeText("SelectedEvidence",problemPanel.transform,"",new Vector2(0,-91),new Vector2(605,134),27,Hex("#E8E5DD"));
        research.selectedEvidenceText.alignment=TextAlignmentOptions.TopLeft;
        Button check=MakeButton("VerifyQuestionButton",problemPanel.transform,"比對已選資料",new Vector2(-145,-195),new Vector2(320,54),Hex("#A97A44"),27);
        UnityEventTools.AddPersistentListener(check.onClick,research.CheckQuestion);
        Button clear=MakeButton("ClearQueryButton",problemPanel.transform,"清空",new Vector2(217,-195),new Vector2(164,54),Hex("#52616C"),24);
        UnityEventTools.AddPersistentListener(clear.onClick,research.ClearChosen);
        research.verifyButton=check;
        GameObject resultView=MakePanel("ResearchResultScroll",problemPanel.transform,new Vector2(0,-285),new Vector2(606,117),Hex("#243642"));
        resultView.AddComponent<RectMask2D>();
        GameObject resultBody=new GameObject("ResultBody",typeof(RectTransform));
        resultBody.transform.SetParent(resultView.transform,false);
        RectTransform resultRect=resultBody.GetComponent<RectTransform>();
        resultRect.anchorMin=new Vector2(0,1); resultRect.anchorMax=new Vector2(1,1);
        resultRect.pivot=new Vector2(.5f,1); resultRect.anchoredPosition=Vector2.zero;resultRect.sizeDelta=Vector2.zero;
        research.resultDetailsText=MakeText("ResearchResultDetails",resultBody.transform,"",Vector2.zero,new Vector2(570,112),27,Hex("#E9DCC6"));
        Place(research.resultDetailsText.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,0),new Vector2(-23,0));
        research.resultDetailsText.alignment=TextAlignmentOptions.TopLeft;
        research.resultDetailsText.overflowMode=TextOverflowModes.Overflow;
        ContentSizeFitter resultFitter=research.resultDetailsText.gameObject.AddComponent<ContentSizeFitter>();
        resultFitter.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        ScrollRect resultScroll=resultView.AddComponent<ScrollRect>();
        resultScroll.viewport=resultView.GetComponent<RectTransform>();
        resultScroll.content=research.resultDetailsText.rectTransform;
        resultScroll.horizontal=false; resultScroll.vertical=true;
        resultScroll.movementType=ScrollRect.MovementType.Clamped;
        InvestigationLeadPopup popup = FindObject<InvestigationLeadPopup>();
        research.leadPopup = popup;
        // 筆記本橘字可點擊送查詢區。
        if (notebookText != null)
        {
            CaseNotebookLinkHandler links=notebookText.gameObject.GetComponent<CaseNotebookLinkHandler>();
            if (links==null) links=notebookText.gameObject.AddComponent<CaseNotebookLinkHandler>();
            links.research=research;
        }

        // 3. 黃色關鍵字飛進底部筆記本的視覺提示。
        GameObject flightManager = new GameObject("CaseClueFlightManager");
        CaseClueFlyFeedback flying = flightManager.AddComponent<CaseClueFlyFeedback>();
        flying.canvas = canvasGO.GetComponent<Canvas>();
        flying.targetTab = tab;
        GameObject paper = MakePanel("ClueFlyingCard", root, new Vector2(0,-100), new Vector2(440,75), Hex("#EBD2A2"));
        CanvasGroup paperGroup=paper.AddComponent<CanvasGroup>();
        paperGroup.blocksRaycasts=false; paperGroup.interactable=false;
        flying.flyingCard=paper.GetComponent<RectTransform>();
        flying.flyingLabel=MakeText("ClueFlyingLabel",paper.transform,"",Vector2.zero,new Vector2(421,68),27,Hex("#463522"));
        paper.SetActive(false);

        // 4. 乾淨的 HUD：兩塊卡片，分別顯示數值，原數值腳本仍指向原本 TMP。
        MakeHUD(root, "ReputationHUD", "ReputationText", "ReputationDeltaText", true);
        MakeHUD(root, "JusticeHUD", "JusticeText", "JusticeDeltaText", false);
        StatChangePopup statPopup = FindObject<StatChangePopup>();
        if (statPopup != null)
        {
            statPopup.holdDuration = 1.1f;
            statPopup.riseDuration = .3f;
            statPopup.fadeDuration = .55f;
            statPopup.riseDistance = 42f;
        }
        GameObject flowStatus = FindGO(root,"FlowStatusText");
        if (flowStatus!=null) flowStatus.SetActive(false); // 移除與公正值重疊的小字
        GameObject nextVisit = FindGO(root,"NextVisitButton");
        if (nextVisit!=null)
        {
            Place(nextVisit.GetComponent<RectTransform>(),new Vector2(1,0),new Vector2(1,0),new Vector2(1,0),new Vector2(-54,92),new Vector2(295,68));
            Image image = nextVisit.GetComponent<Image>();
            if (image!=null) image.color=Hex("#66503A");
            TMP_Text label=nextVisit.GetComponentInChildren<TMP_Text>(true);
            if (label!=null) { label.text="下一位居民";label.fontSize=27; }
            nextVisit.SetActive(false);
        }
        GameObject toast=FindGO(root,"CaseFeedbackToast");
        if(toast!=null)
        {
            Place(toast.GetComponent<RectTransform>(),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-175),new Vector2(785,92));
            Image image=toast.GetComponent<Image>();
            if(image!=null)image.color=Hex("#253544E8");
            TMP_Text label=FindTMP(toast.transform,"ToastText");
            if(label!=null){label.fontSize=26;PlaceCenter(label.rectTransform,Vector2.zero,new Vector2(738,75));}
        }
        // 5. 舊版新手教學依賴舊兩線索面板，改成新介面內的文字引導。
        InvestigationTutorial tutorial = FindObject<InvestigationTutorial>();
        if (tutorial!=null)
        {
            tutorial.useNewGuidance=true;
            if(tutorial.tutorialPanel!=null)tutorial.tutorialPanel.SetActive(false);
            if(tutorial.tutorialArrow!=null)tutorial.tutorialArrow.gameObject.SetActive(false);
        }
        // 即使電腦為全畫面，仍可從底部拉起筆記本。
        notebookGO.transform.SetAsLastSibling();
        hot.transform.SetAsLastSibling();
        if (toast!=null) toast.transform.SetAsLastSibling();
        paper.transform.SetAsLastSibling();
        notebookGO.SetActive(false);
        GameObject night=FindGO(root,"NightActionPanel"); if(night!=null)night.SetActive(false);
        GameObject patrol=FindGO(root,"PatrolScenePanel"); if(patrol!=null)patrol.SetActive(false);
        GameObject morning=FindGO(root,"MorningTransitionPanel");if(morning!=null)morning.SetActive(false);
        screen.SetActive(false);  // 父層開啟後由 CaseResearchUI.OnEnable() 控制
        EditorUtility.SetDirty(notebook);
        EditorUtility.SetDirty(research);
        if(tutorial!=null)EditorUtility.SetDirty(tutorial);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("共用場景已更新", "底部抽拉筆記本、關鍵字飛入回饋、電腦搜尋與案件問題，以及 HUD 已加到 DialoguePrototype共編。\n\n備份位置："+backup+"\n\n請先 Play 測試，不要立刻 Push。", "好");
    }

    private static void MakeHUD(Transform canvas, string hudName, string statusName, string deltaName, bool left)
    {
        TMP_Text status=FindTMP(canvas,statusName);
        TMP_Text delta=FindTMP(canvas,deltaName);
        if(status==null)return;
        GameObject panel = MakePanel(hudName,canvas,Vector2.zero,new Vector2(490,126),Hex("#172733ED"));
        Place(panel.GetComponent<RectTransform>(),new Vector2(left?0:1,1),new Vector2(left?0:1,1),new Vector2(left?0:1,1),new Vector2(left?46:-46,-28),new Vector2(490,126));
        panel.transform.SetAsFirstSibling();
        status.transform.SetParent(panel.transform,false);
        PlaceCenter(status.rectTransform,new Vector2(0,0),new Vector2(465,105));
        status.fontSize=55;
        status.fontStyle=FontStyles.Bold;
        status.color=Hex("#FFF3DE");
        status.alignment=TextAlignmentOptions.Center;
        if(delta!=null)
        {
            delta.transform.SetParent(panel.transform,false);
            PlaceCenter(delta.rectTransform,new Vector2(0,-132),new Vector2(450,88));
            delta.fontSize=47;
            delta.fontStyle=FontStyles.Bold;
            delta.alignment=TextAlignmentOptions.Center;
        }
    }

    private static void MoveNotebookButton(Transform parent,string name,Vector2 pos)
    {
        Transform t=parent.Find(name);
        if(t==null)return;
        PlaceCenter(t.GetComponent<RectTransform>(),pos,new Vector2(204,55));
        TMP_Text label=t.GetComponentInChildren<TMP_Text>(true);
        if(label!=null)label.fontSize=24;
    }

    private static TMP_InputField MakeSearchInput(Transform parent,Vector2 pos,Vector2 size)
    {
        GameObject root=MakePanel("ClueSearchInput",parent,pos,size,Hex("#E9E7DF"));
        TMP_InputField input=root.AddComponent<TMP_InputField>();
        GameObject viewport=MakePanel("TextArea",root.transform,Vector2.zero,new Vector2(size.x-28,size.y-12),new Color(1,1,1,0));
        viewport.AddComponent<RectMask2D>();
        TMP_Text placeholder=MakeText("Placeholder",viewport.transform,"輸入關鍵字／人物／地點…",Vector2.zero,new Vector2(size.x-44,size.y-15),25,Hex("#7F8486"));
        placeholder.alignment=TextAlignmentOptions.MidlineLeft;
        TMP_Text text=MakeText("Text",viewport.transform,"",Vector2.zero,new Vector2(size.x-44,size.y-15),26,Hex("#172733"));
        text.alignment=TextAlignmentOptions.MidlineLeft;
        input.textViewport=viewport.GetComponent<RectTransform>();
        input.placeholder=placeholder;
        input.textComponent=(TextMeshProUGUI)text;
        input.lineType=TMP_InputField.LineType.SingleLine;
        return input;
    }

    private static TMP_FontAsset FindFont()
    {
        string[] assets=AssetDatabase.FindAssets("NotoSansTC t:TMP_FontAsset");
        if(assets.Length==0)assets=AssetDatabase.FindAssets("Noto t:TMP_FontAsset");
        return assets.Length>0?AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(assets[0])):TMP_Settings.defaultFontAsset;
    }

    private static GameObject FindGO(Transform root,string name)
    {
        Transform t=FindNested(root,name);
        return t!=null?t.gameObject:null;
    }
    private static TMP_Text FindTMP(Transform root,string name)
    {
        Transform t=FindNested(root,name);
        return t!=null?t.GetComponent<TMP_Text>():null;
    }
    private static Transform FindNested(Transform root,string name)
    {
        if(root.name==name)return root;
        for(int i=0;i<root.childCount;i++)
        {
            Transform t=FindNested(root.GetChild(i),name);
            if(t!=null)return t;
        }
        return null;
    }
    private static T FindObject<T>() where T : UnityEngine.Object { return UnityEngine.Object.FindFirstObjectByType<T>(FindObjectsInactive.Include); }

    private static void Place(RectTransform rt,Vector2 min,Vector2 max,Vector2 pivot,Vector2 pos,Vector2 size)
    {
        rt.anchorMin=min;rt.anchorMax=max;rt.pivot=pivot;
        rt.anchoredPosition=pos;rt.sizeDelta=size;
        rt.localScale=Vector3.one;
    }
    private static void PlaceCenter(RectTransform rt,Vector2 pos,Vector2 size)
    {
        Place(rt,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),pos,size);
    }
    private static Color Hex(string text)
    {
        Color c;
        return ColorUtility.TryParseHtmlString(text,out c)?c:Color.white;
    }
    private static GameObject MakePanel(string name,Transform parent,Vector2 pos,Vector2 size,Color color)
    {
        GameObject go = new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.transform.SetParent(parent,false);
        PlaceCenter(go.GetComponent<RectTransform>(),pos,size);
        Image image=go.GetComponent<Image>(); image.color=color;
        return go;
    }
    private static TMP_Text MakeText(string name,Transform parent,string value,Vector2 pos,Vector2 size,int fontsize,Color color)
    {
        GameObject go = new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));
        go.transform.SetParent(parent,false);
        PlaceCenter(go.GetComponent<RectTransform>(),pos,size);
        TextMeshProUGUI text=go.GetComponent<TextMeshProUGUI>();
        text.font=font;text.text=value;text.color=color;text.fontSize=fontsize;
        text.alignment=TextAlignmentOptions.Center;
        text.overflowMode=TextOverflowModes.Truncate;
        text.raycastTarget=false;
        return text;
    }
    private static Button MakeButton(string name,Transform parent,string value,Vector2 pos,Vector2 size,Color color,int sizeFont)
    {
        GameObject go=MakePanel(name,parent,pos,size,color);
        Button b=go.AddComponent<Button>();b.targetGraphic=go.GetComponent<Image>();
        TMP_Text text=MakeText("Label",go.transform,value,Vector2.zero,new Vector2(size.x-16,size.y-7),sizeFont,Hex("#FFF5E9"));
        text.alignment=TextAlignmentOptions.Center;
        return b;
    }
}
#endif
