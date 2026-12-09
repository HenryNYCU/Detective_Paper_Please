#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Unity 上方選單：Tools > 輿論與罪惡 > 整合至共用場景
// 直接更新現有 DialoguePrototype共編.unity，保留同一個場景 GUID。
// 執行前先備份 .unity 原始檔；遇到重複建立會停止。
public static class CaseDemoUIBuilder
{
    private static TMP_FontAsset chosenFont;

    [MenuItem("Tools/輿論與罪惡/整合至共用場景")]
    public static void Build()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        DialogueManager dialogue = Object.FindFirstObjectByType<DialogueManager>();
        OfficeInteraction office = Object.FindFirstObjectByType<OfficeInteraction>();
        InvestigationTutorial tutorial = Object.FindFirstObjectByType<InvestigationTutorial>();
        if (canvas == null || dialogue == null || office == null)
        {
            EditorUtility.DisplayDialog("尚不能建立", "請先開啟 DialoguePrototype共編 場景，確認 Canvas、DialogueManager、OfficeInteraction 都存在。", "好");
            return;
        }
        if (GameObject.Find("DeskNotebookManager") != null)
        {
            EditorUtility.DisplayDialog("已建立過", "此場景已存在 DeskNotebookManager；為避免重複建立 UI，此次不做修改。", "好");
            return;
        }
        Scene scene = SceneManager.GetActiveScene();
        const string sharedScene = "Assets/Scenes/DialoguePrototype共編.unity";
        if (scene.path != sharedScene)
        {
            EditorUtility.DisplayDialog("場景不正確",
                "請從 Assets/Scenes 開啟 DialoguePrototype共編.unity。\n\n為避免修改別人的場景，本工具只允許整合到這個共用場景。", "好");
            return;
        }
        if (!EditorUtility.DisplayDialog("整合到共用場景",
            "此操作會在現有 DialoguePrototype共編.unity 加入筆記本、通知與日夜流程 UI。\n\n不會另存新場景，但會先備份原本的 .unity 檔。請確認已在 GitHub Desktop 提交或儲存目前變更。",
            "整合並備份", "取消")) return;

        // 先保存目前場景，將確切的現行版本備份到 Assets 外面。
        // 不會建立第二份 .unity 在 Assets/Scenes，也不改原本 .meta / GUID。
        if (!EditorSceneManager.SaveScene(scene))
        {
            EditorUtility.DisplayDialog("取消整合", "場景尚未保存，沒有建立任何新介面。", "好");
            return;
        }
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string backupRoot = Path.Combine(projectRoot,
            "CaseDemoBackups_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        string sceneBackup = Path.Combine(backupRoot, "Assets/Scenes/DialoguePrototype共編.unity");
        Directory.CreateDirectory(Path.GetDirectoryName(sceneBackup));
        File.Copy(Path.Combine(projectRoot, sharedScene), sceneBackup, false);

        chosenFont = FindFont();
        Transform root = canvas.transform;

        // 1. Notebook & hotspot
        GameObject notebookManagerObj = new GameObject("DeskNotebookManager");
        DeskNotebookUI notebook = notebookManagerObj.AddComponent<DeskNotebookUI>();
        notebook.visibleEntriesPerPage = 3;

        GameObject hotspot = MakePanel("NotebookDeskHotspot",root,new Vector2(0,-115),new Vector2(285,150),new Color(1,1,1,0));
        Button hotButton = hotspot.AddComponent<Button>();
        hotButton.targetGraphic = hotspot.GetComponent<Image>();
        hotButton.transition = Selectable.Transition.None;
        MakeText("NotebookHoverHint",hotspot.transform,"翻閱桌上的調查筆記",new Vector2(0,-96),new Vector2(350,38),18, new Color(0.98f,0.92f,0.81f));

        GameObject notebookPanel = MakePanel("DeskNotebookPanel",root,Vector2.zero,new Vector2(930,675),Hex("#F2E6D1"));
        MakeText("NotebookTitle",notebookPanel.transform,"案件 001｜探長的筆記本",new Vector2(0,285),new Vector2(800,58),32,Hex("#42372D"));
        TextMeshProUGUI notebookText = MakeText("NotebookPagesText",notebookPanel.transform,"",new Vector2(0,20),new Vector2(795,480),23,Hex("#42372D"));
        notebookText.alignment = TextAlignmentOptions.TopLeft;
        notebookText.overflowMode = TextOverflowModes.Truncate;
        TextMeshProUGUI pageHint=MakeText("NotebookPageHint",notebookPanel.transform,"",new Vector2(0,-265),new Vector2(580,40),17,Hex("#66513F"));
        Button prev=MakeButton("NotebookPrevButton",notebookPanel.transform,"上一頁",new Vector2(-275,-300),new Vector2(160,50));
        Button next=MakeButton("NotebookNextButton",notebookPanel.transform,"下一頁",new Vector2(275,-300),new Vector2(160,50));
        Button close=MakeButton("NotebookCloseButton",notebookPanel.transform,"關閉筆記",new Vector2(0,-300),new Vector2(160,50));
        notebook.notebookHotspot=hotspot;
        notebook.notebookPanel=notebookPanel;
        notebook.notebookPagesText=notebookText;
        notebook.pageHintText=pageHint;
        UnityEventTools.AddPersistentListener(hotButton.onClick,notebook.OpenNotebook);
        UnityEventTools.AddPersistentListener(prev.onClick,notebook.PreviousPage);
        UnityEventTools.AddPersistentListener(next.onClick,notebook.NextPage);
        UnityEventTools.AddPersistentListener(close.onClick,notebook.CloseNotebook);

        // 2. Next visitor button
        Button nextVisit = MakeButton("NextVisitButton",root,"接待下一位居民",new Vector2(500,-325),new Vector2(300,70));
        TextMeshProUGUI nextLabel = nextVisit.GetComponentInChildren<TextMeshProUGUI>();
        TextMeshProUGUI status = MakeText("FlowStatusText",root,"",new Vector2(0,465),new Vector2(1120,48),23,Hex("#F3F2EE"));

        // 3. Day1 night choice panel
        GameObject nightPanel = MakePanel("NightActionPanel",root,Vector2.zero,new Vector2(980,675),Hex("#25313B"));
        MakeText("NightTitle",nightPanel.transform,"夜晚，警局只剩下一盞燈。",new Vector2(0,270),new Vector2(880,65),36,Hex("#F4EEE2"));
        TextMeshProUGUI nightStatus=MakeText("NightStatusText",nightPanel.transform,"",new Vector2(0,80),new Vector2(800,265),25,Hex("#E5E6E3"));
        nightStatus.alignment=TextAlignmentOptions.TopLeft;
        Button organize=MakeButton("NightOrganizeButton",nightPanel.transform,"整理案件板",new Vector2(-215,-230),new Vector2(290,75));
        Button patrol=MakeButton("NightPatrolButton",nightPanel.transform,"巡街聽民意",new Vector2(215,-230),new Vector2(290,75));

        // 4. Street visual state, using existing scene without touching SceneManager.
        GameObject patrolScene=MakePanel("PatrolScenePanel",root,Vector2.zero,new Vector2(1110,750),Hex("#182735"));
        MakeText("PatrolTitle",patrolScene.transform,"夜・巡街",new Vector2(0,230),new Vector2(950,70),44,Hex("#E3BA85"));
        TextMeshProUGUI patrolText=MakeText("PatrolSceneText",patrolScene.transform,"",new Vector2(0,25),new Vector2(870,310),28,Hex("#F1EEE8"));
        Button patrolReturn=MakeButton("PatrolReturnButton",patrolScene.transform,"結束巡街，迎接天明",new Vector2(0,-275),new Vector2(450,70));

        // 5. New morning/ending overlay
        GameObject morning=MakePanel("MorningTransitionPanel",root,Vector2.zero,new Vector2(1020,675),Hex("#354552"));
        MakeText("MorningTitle",morning.transform,"隔日清晨・案件仍未落幕",new Vector2(0,255),new Vector2(920,68),36,Hex("#E8CFA9"));
        TextMeshProUGUI morningText=MakeText("MorningTransitionText",morning.transform,"",new Vector2(0,20),new Vector2(845,340),27,Hex("#F0F1EF"));
        Button startMorning=MakeButton("StartMorningButton",morning.transform,"開始新的一天",new Vector2(0,-255),new Vector2(350,72));

        // 6. Feedback toast must appear on top, and NEVER block clicks.
        GameObject toast = MakePanel("CaseFeedbackToast",root,new Vector2(0,385),new Vector2(1070,86),Hex("#25313B"));
        CanvasGroup toastGroup = toast.AddComponent<CanvasGroup>();
        toastGroup.alpha=0;
        toastGroup.interactable=false;
        toastGroup.blocksRaycasts=false;
        CaseFeedbackToast toastScript=toast.AddComponent<CaseFeedbackToast>();
        TextMeshProUGUI toastText=MakeText("ToastText",toast.transform,"",Vector2.zero,new Vector2(1000,75),23,Hex("#F8F4EB"));
        toastScript.messageText=toastText;

        // 7. Case archive and day flow
        GameObject archiveObject = new GameObject("CaseEvidenceArchiveManager");
        archiveObject.AddComponent<CaseEvidenceArchive>();
        GameObject flowObject = new GameObject("CaseFlowManager");
        CaseDayFlow flow=flowObject.AddComponent<CaseDayFlow>();
        flow.dialogueManager=dialogue;
        flow.officeInteraction=office;
        flow.deskNotebook=notebook;
        flow.investigationTutorial=tutorial;
        flow.day1Visits = new [] {
            LoadVisit("Assets/StoryData/Day1/Visit_D1_Claire.asset"),
            LoadVisit("Assets/StoryData/Day1/Visit_D1_XieBao.asset"),
            LoadVisit("Assets/StoryData/Day1/Visit_D1_LaoCai.asset")};
        flow.day2Visits = new [] {
            LoadVisit("Assets/StoryData/Day2/Visit_D2_Doctor.asset"),
            LoadVisit("Assets/StoryData/Day2/Visit_D2_LaoWei.asset")};
        flow.nextVisitButton=nextVisit.gameObject;
        flow.nextVisitButtonText=nextLabel;
        flow.nightActionPanel=nightPanel;
        flow.nightStatusText=nightStatus;
        flow.flowStatusText=status;
        flow.patrolScenePanel=patrolScene;
        flow.patrolSceneText=patrolText;
        flow.morningTransitionPanel=morning;
        flow.morningTransitionText=morningText;
        UnityEventTools.AddPersistentListener(nextVisit.onClick,flow.NextStep);
        UnityEventTools.AddPersistentListener(organize.onClick,flow.NightOrganize);
        UnityEventTools.AddPersistentListener(patrol.onClick,flow.NightPatrol);
        UnityEventTools.AddPersistentListener(patrolReturn.onClick,flow.FinishPatrolView);
        UnityEventTools.AddPersistentListener(startMorning.onClick,flow.StartMorning);

        EditorUtility.SetDirty(flow);
        EditorUtility.SetDirty(notebook);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        EditorUtility.DisplayDialog("整合完成", "已更新現有 DialoguePrototype共編.unity。\n\n原版場景已備份至專案根目錄 CaseDemoBackups_... 資料夾。\n\n請檢查 Console，調整 NotebookDeskHotspot 後按 Play 測試；確認沒問題再用 GitHub Desktop Commit / Push。", "開始測試");
    }

    static VisitData LoadVisit(string path)
    {
        VisitData data=AssetDatabase.LoadAssetAtPath<VisitData>(path);
        if (data==null) Debug.LogError("找不到劇本資產："+path);
        return data;
    }

    static TMP_FontAsset FindFont()
    {
        string[] guids=AssetDatabase.FindAssets("NotoSansTC t:TMP_FontAsset");
        if (guids.Length==0) guids=AssetDatabase.FindAssets("Noto t:TMP_FontAsset");
        if (guids.Length==0) return TMP_Settings.defaultFontAsset;
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
    }

    static Color Hex(string v)
    {
        Color color;
        if (ColorUtility.TryParseHtmlString(v,out color)) return color;
        return Color.white;
    }

    static GameObject MakePanel(string name,Transform parent,Vector2 position,Vector2 size,Color color)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=new Vector2(0.5f,0.5f);
        rt.pivot=new Vector2(0.5f,0.5f);
        rt.anchoredPosition=position;
        rt.sizeDelta=size;
        Image img=go.GetComponent<Image>();
        img.color=color;
        img.raycastTarget=true;
        return go;
    }

    static TextMeshProUGUI MakeText(string name,Transform parent,string text,Vector2 position,Vector2 size,float fontSize,Color color)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));
        go.transform.SetParent(parent,false);
        RectTransform rt=go.GetComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=new Vector2(0.5f,0.5f);
        rt.pivot=new Vector2(0.5f,0.5f);
        rt.anchoredPosition=position;
        rt.sizeDelta=size;
        TextMeshProUGUI tmp=go.GetComponent<TextMeshProUGUI>();
        tmp.font=chosenFont;
        tmp.text=text;
        tmp.fontSize=fontSize;
        tmp.color=color;
        tmp.richText=true;
        tmp.enableWordWrapping=true;
        tmp.alignment=TextAlignmentOptions.Center;
        tmp.raycastTarget=false;
        return tmp;
    }

    static Button MakeButton(string name,Transform parent,string text,Vector2 position,Vector2 size)
    {
        GameObject go=MakePanel(name,parent,position,size,Hex("#987750"));
        Button button=go.AddComponent<Button>();
        button.targetGraphic=go.GetComponent<Image>();
        ColorBlock block=button.colors;
        block.highlightedColor=Hex("#B89C72");
        block.pressedColor=Hex("#5C4A37");
        button.colors=block;
        MakeText("Label",go.transform,text,Vector2.zero,new Vector2(size.x-15,size.y-8),23,Hex("#FFF9F0"));
        return button;
    }
}
#endif
