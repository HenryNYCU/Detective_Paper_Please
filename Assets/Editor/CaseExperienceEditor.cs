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

// One-time upgrade of the existing scene. No VisitData, R/J rules, .meta, or alternate scenes are overwritten.
public static class CaseExperienceEditor
{
    private const string ScenePath = "Assets/Scenes/DialoguePrototype共編.unity";
    private const string ArtPath = "Assets/Art/CaseExperience/";
    private const string AudioPath = "Assets/Audio/CaseExperience/";
    private static TMP_FontAsset font;

    [MenuItem("Tools/輿論與罪惡/04 一次整合序章與操作介面")]
    public static void Upgrade()
    {
        if (EditorApplication.isPlaying) { EditorUtility.DisplayDialog("請先停止", "必須退出 Play 模式。", "好"); return; }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath) { EditorUtility.DisplayDialog("開錯場景", "請開啟 Assets/Scenes/DialoguePrototype共編.unity。", "好"); return; }
        GameObject canvas = GameObject.Find("Canvas");
        GameObject notePanel = canvas != null ? Find(canvas.transform,"DeskNotebookPanel") : null;
        GameObject board = canvas != null ? Find(canvas.transform,"InvestigationBoardPanel") : null;
        GameObject researchScreen=board != null ? Find(board.transform,"CaseResearchScreen") : null;
        CaseDayFlow flow = UnityEngine.Object.FindFirstObjectByType<CaseDayFlow>(FindObjectsInactive.Include);
        DialogueManager dialogue = UnityEngine.Object.FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
        DeskNotebookUI notebook=UnityEngine.Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
        OfficeInteraction office=UnityEngine.Object.FindFirstObjectByType<OfficeInteraction>(FindObjectsInactive.Include);
        if (canvas==null || notePanel==null || researchScreen==null || flow==null || dialogue==null || notebook==null || office==null)
        { EditorUtility.DisplayDialog("缺少 UI 2.0", "請確認目前仍是 UI 2.0：Canvas/DeskNotebookPanel、Canvas/InvestigationBoardPanel/CaseResearchScreen、CaseFlowManager。不要執行舊版重建工具。", "好"); return; }
        if (Find(canvas.transform,"OpeningSequencePanel")!=null || Find(board.transform,"CaseRecordsScreen")!=null)
        { EditorUtility.DisplayDialog("已安裝", "偵測到新版序章或紀錄介面；工具不會重複建立。", "好"); return; }
        if (!EditorUtility.DisplayDialog("升級現有共編場景", "先備份 DialoguePrototype共編.unity，再加入序章、敲門互動、紙本筆記美術、音效、人物訪談檢索及證物檔案。\n\n不修改任何 VisitData 或原本的劇情旗標。", "備份並更新", "取消")) return;
        if (!EditorSceneManager.SaveScene(scene)) return;
        string project=Directory.GetParent(Application.dataPath).FullName;
        string backup=Path.Combine(project,"CaseExperienceBackups_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        string dest=Path.Combine(backup,ScenePath);
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        File.Copy(Path.Combine(project,ScenePath),dest);
        font=FindFont();
        Transform root=canvas.transform;

        // Audio manager: clips are isolated placeholders and can be swapped later.
        GameObject audioRoot=new GameObject("CaseExperienceAudioManager");
        CaseExperienceAudio audio=audioRoot.AddComponent<CaseExperienceAudio>();
        audio.effectsSource=audioRoot.AddComponent<AudioSource>();
        audio.ambienceSource=audioRoot.AddComponent<AudioSource>();
        audio.ambienceSource.playOnAwake=false; audio.effectsSource.playOnAwake=false;
        audio.knock=Clip("knock.wav");audio.paper=Clip("paper.wav");audio.page=Clip("page.wav");
        audio.click=Clip("click.wav");audio.note=Clip("note.wav");audio.door=Clip("door.wav");audio.ambience=Clip("ambient_placeholder.wav");audio.footsteps=Clip("footsteps.wav");audio.arrival=Clip("arrival.wav");

        // 1) A low paper drawer on the bottom. Existing notebook references and animations are reused.
        Image notebookImage=notePanel.GetComponent<Image>();
        if (notebookImage!=null) { notebookImage.sprite=Sprite("NotebookPaper.png");notebookImage.type=Image.Type.Simple;notebookImage.color=Color.white; }
        Place(notePanel.GetComponent<RectTransform>(),new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(275,0),new Vector2(1020,545));
        notebook.visibleEntriesPerPage=2;
        if (notebook.notebookPagesText != null) notebook.notebookPagesText.raycastTarget = true;
        ResizeText(notePanel.transform,"NotebookTitle",new Vector2(0,218),new Vector2(845,55),31,new Color32(63,53,43,255));
        ResizeText(notePanel.transform,"NotebookPagesText",new Vector2(0,-12),new Vector2(840,320),29,new Color32(69,55,43,255));
        ResizeText(notePanel.transform,"NotebookPageHint",new Vector2(0,-195),new Vector2(840,42),18,new Color32(105,85,63,255));
        MoveButton(notePanel.transform,"NotebookPrevButton",new Vector2(-330,-240),new Vector2(182,49),21);
        MoveButton(notePanel.transform,"NotebookNextButton",new Vector2(330,-240),new Vector2(182,49),21);
        MoveButton(notePanel.transform,"NotebookCloseButton",new Vector2(0,-240),new Vector2(182,49),21);
        string[] tabNames={"全部","人物","時間／地點","文件／證物"};
        for(int i=0;i<4;i++)
        {
            Button b=MakeButton("NotebookFilter"+i,notePanel.transform,tabNames[i],new Vector2(-309+i*205,165),new Vector2(195,48),new Color32(115,88,61,255),21);
            switch(i)
            {
                case 0:UnityEventTools.AddPersistentListener(b.onClick,notebook.ShowAll);break;
                case 1:UnityEventTools.AddPersistentListener(b.onClick,notebook.ShowPeople);break;
                case 2:UnityEventTools.AddPersistentListener(b.onClick,notebook.ShowTimeline);break;
                case 3:UnityEventTools.AddPersistentListener(b.onClick,notebook.ShowDocuments);break;
            }
        }
        GameObject tab=Find(root,"NotebookDeskHotspot");
        if(tab!=null)
        {
            Image tabImg=tab.GetComponent<Image>();
            if (tabImg!=null){tabImg.sprite=Sprite("NoteTab.png");tabImg.type=Image.Type.Simple;tabImg.color=Color.white;}
            Place(tab.GetComponent<RectTransform>(),new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,0),new Vector2(350,68));
            TMP_Text tabText=FindText(tab.transform,"NotebookHoverHint");
            if(tabText!=null){tabText.fontSize=24;tabText.color=new Color32(251,242,222,255);}
        }

        // 2) Replace the ambiguous check-all query with a read-only archive and real comparison of actual visits.
        CaseResearchUI oldResearch=board.GetComponent<CaseResearchUI>();
        if(oldResearch!=null) oldResearch.enabled=false;
        GameObject oldScreen=researchScreen;
        foreach(Transform child in oldScreen.transform) child.gameObject.SetActive(false);
        oldScreen.SetActive(true); // The parent board is disabled until opened; this child must be ready.
        GameObject recordsRoot=Panel("CaseRecordsScreen",oldScreen.transform,Vector2.zero,new Vector2(1460,885),new Color32(37,50,59,255));
        recordsRoot.transform.SetAsLastSibling();
        CaseRecordsUI records=recordsRoot.AddComponent<CaseRecordsUI>();
        records.recordsRoot=recordsRoot;
        MakeText("RecordsTitle",recordsRoot.transform,"警局調查檔案  /  案件 001",new Vector2(-245,386),new Vector2(845,63),38,new Color32(248,236,218,255),TextAlignmentOptions.Left);
        Button closeRecords=MakeButton("CloseCaseRecords",recordsRoot.transform,"返回訪談紀錄",new Vector2(580,384),new Vector2(230,60),new Color32(106,77,53,255),24);
        InvestigationBoardUI boardUI=UnityEngine.Object.FindFirstObjectByType<InvestigationBoardUI>(FindObjectsInactive.Include);
        if(boardUI!=null)UnityEventTools.AddPersistentListener(closeRecords.onClick,boardUI.CloseBoard);
        GameObject left=Panel("RecordListPane",recordsRoot.transform,new Vector2(-355,-27),new Vector2(665,705),new Color32(54,69,77,255));
        records.recordsTab=MakeButton("VisitArchiveTab",left.transform,"訪談紀錄",new Vector2(-153,298),new Vector2(290,54),new Color32(173,128,74,255),26);
        records.exhibitsTab=MakeButton("ExhibitArchiveTab",left.transform,"證物檔案",new Vector2(153,298),new Vector2(290,54),new Color32(79,93,99,255),26);
        UnityEventTools.AddPersistentListener(records.recordsTab.onClick,records.ShowRecords);
        UnityEventTools.AddPersistentListener(records.exhibitsTab.onClick,records.ShowExhibits);
        records.searchInput=MakeInput(left.transform,new Vector2(0,222),new Vector2(600,57));
        records.listCountText=MakeText("RecordCount",left.transform,"",new Vector2(0,161),new Vector2(585,38),22,new Color32(235,216,187,255),TextAlignmentOptions.Left);
        RectTransform listContent=MakeScroll(left.transform,"RecordListScroll",new Vector2(0,-93),new Vector2(603,452),true);
        records.resultContent=listContent;
        Button template=MakeButton("RecordRowTemplate",listContent,"",Vector2.zero,new Vector2(570,94),new Color32(80,96,106,255),25);
        LayoutElement layout=template.gameObject.AddComponent<LayoutElement>();layout.preferredHeight=94;
        TMP_Text templateText=template.GetComponentInChildren<TMP_Text>(true);
        if(templateText!=null){templateText.alignment=TextAlignmentOptions.MidlineLeft;templateText.rectTransform.sizeDelta=new Vector2(525,90);templateText.enableAutoSizing=true;templateText.fontSizeMin=18;templateText.fontSizeMax=25;}
        template.gameObject.SetActive(false);
        records.rowTemplate=template;
        Image folderMaterial=left.GetComponent<Image>();
        if(folderMaterial!=null){folderMaterial.sprite=Sprite("EvidenceFolder.png");folderMaterial.color=Color.white;}
        GameObject right=Panel("RecordDocumentPane",recordsRoot.transform,new Vector2(355,-27),new Vector2(665,705),new Color32(227,217,197,255));
        Image archiveMaterial=right.GetComponent<Image>();
        if(archiveMaterial!=null){archiveMaterial.sprite=Sprite("ArchivePaper.png");archiveMaterial.color=Color.white;}
        records.documentTitleText=MakeText("DocumentTitle",right.transform,"選取左側資料",new Vector2(0,295),new Vector2(594,61),29,new Color32(58,51,43,255),TextAlignmentOptions.Left);
        records.documentBodyText=MakeScrollableText(right.transform,"RecordTextScroll",new Vector2(0,-15),new Vector2(593,532),26,new Color32(64,57,47,255));
        records.comparisonButton=MakeButton("CompareVisitButton",right.transform,"比較前後訪談",new Vector2(0,-317),new Vector2(350,53),new Color32(135,98,62,255),25);
        UnityEventTools.AddPersistentListener(records.comparisonButton.onClick,records.CompareSelectedPerson);
        records.comparisonButton.gameObject.SetActive(false);
        records.hintText=MakeText("ArchiveHelp",recordsRoot.transform,"",new Vector2(-25,-415),new Vector2(1250,43),20,new Color32(218,208,189,255),TextAlignmentOptions.Center);
        GameObject compare=Panel("ComparisonOverlay",recordsRoot.transform,Vector2.zero,new Vector2(1400,800),new Color32(37,50,59,255));
        records.comparePanel=compare;
        MakeText("CompareHeader",compare.transform,"比較前後訪談",new Vector2(-330,337),new Vector2(560,63),34,new Color32(244,228,199,255),TextAlignmentOptions.Left);
        Button closeComparison=MakeButton("CloseComparison",compare.transform,"返回檔案",new Vector2(538,336),new Vector2(220,53),new Color32(113,89,63,255),24);
        UnityEventTools.AddPersistentListener(closeComparison.onClick,records.CloseCompare);
        GameObject ca=Panel("PreviousVisit",compare.transform,new Vector2(-344,-25),new Vector2(660,645),new Color32(230,219,198,255));
        GameObject cb=Panel("LatestVisit",compare.transform,new Vector2(344,-25),new Vector2(660,645),new Color32(230,219,198,255));
        Image caImage=ca.GetComponent<Image>(), cbImage=cb.GetComponent<Image>();
        if(caImage!=null){caImage.sprite=Sprite("ArchivePaper.png");caImage.color=Color.white;}
        if(cbImage!=null){cbImage.sprite=Sprite("ArchivePaper.png");cbImage.color=Color.white;}
        records.compareLeftTitle=MakeText("EarlierTitle",ca.transform,"",new Vector2(0,275),new Vector2(570,55),27,new Color32(60,51,44,255),TextAlignmentOptions.Left);
        records.compareRightTitle=MakeText("NewerTitle",cb.transform,"",new Vector2(0,275),new Vector2(570,55),27,new Color32(60,51,44,255),TextAlignmentOptions.Left);
        records.compareLeftBody=MakeScrollableText(ca.transform,"EarlierTranscript",new Vector2(0,-35),new Vector2(560,530),23,new Color32(65,55,45,255));
        records.compareRightBody=MakeScrollableText(cb.transform,"NewerTranscript",new Vector2(0,-35),new Vector2(560,530),23,new Color32(65,55,45,255));
        compare.SetActive(false);
        CaseNotebookLinkHandler link=UnityEngine.Object.FindFirstObjectByType<CaseNotebookLinkHandler>(FindObjectsInactive.Include);
        if(link!=null){link.records=records;link.research=null;}
        // Avoid a duplicate, overflowing old notebook within the computer window.
        GameObject computer=Find(root,"ComputerPanel");
        if(computer!=null)
        {
            GameObject oldNotes=Find(computer.transform,"NotebookPanel");
            GameObject openQuery=Find(computer.transform,"OpenNotebookButton");
            if(openQuery==null)openQuery=Find(root,"OpenNotebookButton");
            if(oldNotes!=null && openQuery!=null && openQuery.transform.IsChildOf(oldNotes.transform))openQuery.transform.SetParent(computer.transform,false);
            if(oldNotes!=null)oldNotes.SetActive(false);
            if(openQuery!=null && openQuery.transform.parent==computer.transform)
            {
                Place(openQuery.GetComponent<RectTransform>(),new Vector2(1,1),new Vector2(1,1),new Vector2(1,1),new Vector2(-48,-45),new Vector2(235,58));
                TMP_Text label=openQuery.GetComponentInChildren<TMP_Text>(true);
                if(label!=null){label.text="調查檔案";label.fontSize=24;}
            }
            GameObject transcript=Find(computer.transform,"TranscriptScrollView");
            if(transcript!=null && transcript.transform.parent==computer.transform)
            {
                RectTransform cr=computer.GetComponent<RectTransform>();
                if(cr!=null && cr.sizeDelta.x>900)
                    Place(transcript.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0,-38),new Vector2(cr.rect.width-110,cr.rect.height-230));
            }
        }

        // 3) Replace generic 'next visitor' UI with an actual door hotspot and a separate end-day desk action.
        flow.useDoorReception=true;
        if(flow.nextVisitButton!=null)flow.nextVisitButton.SetActive(false);
        GameObject doorRoot=new GameObject("CaseReceptionManager");
        CaseVisitorDoorController reception=doorRoot.AddComponent<CaseVisitorDoorController>();
        reception.flow=flow;reception.dialogue=dialogue;reception.office=office;reception.notebook=notebook;
        GameObject hit=Panel("DoorInteractionHotspot",root,new Vector2(815,6),new Vector2(230,695),new Color(1,1,1,.003f));
        reception.doorHitArea=hit.GetComponent<RectTransform>();
        Button doorButton=hit.AddComponent<Button>();doorButton.transition=Selectable.Transition.None;doorButton.targetGraphic=hit.GetComponent<Image>();
        reception.doorButton=doorButton;
        UnityEventTools.AddPersistentListener(doorButton.onClick,reception.OpenDoor);
        GameObject glow=new GameObject("DoorOutlineGlow",typeof(RectTransform),typeof(CanvasGroup));
        glow.transform.SetParent(hit.transform,false);
        SetCenter(glow.GetComponent<RectTransform>(),Vector2.zero,new Vector2(227,685));
        reception.doorGlowGroup=glow.GetComponent<CanvasGroup>();
        reception.doorGlowGroup.blocksRaycasts=false;reception.doorGlowGroup.interactable=false;
        Color line=new Color(1f,.96f,.85f,.95f);
        Edge(glow.transform,"GlowTop",new Vector2(0,332),new Vector2(218,6),line);
        Edge(glow.transform,"GlowLeft",new Vector2(-108,0),new Vector2(7,664),line);
        Edge(glow.transform,"GlowRight",new Vector2(108,0),new Vector2(7,664),line);
        Edge(glow.transform,"GlowBottom",new Vector2(0,-332),new Vector2(218,6),line);
        GameObject wave=new GameObject("KnockVisual",typeof(RectTransform),typeof(CanvasGroup));
        wave.transform.SetParent(hit.transform,false);
        SetCenter(wave.GetComponent<RectTransform>(),Vector2.zero,new Vector2(270,500));
        reception.knockWaveGroup=wave.GetComponent<CanvasGroup>();reception.knockWaveGroup.alpha=0;
        reception.knockWaveGroup.blocksRaycasts=false;reception.knockWaveGroup.interactable=false;
        MakeText("KnockPulse",wave.transform,")))",new Vector2(-126,45),new Vector2(150,240),72,new Color32(255,246,223,255),TextAlignmentOptions.Center);
        hit.SetActive(false);
        Button endDay=MakeButton("EveningDeskButton",root,"今日訪談結束｜進入夜晚",new Vector2(650,-443),new Vector2(475,62),new Color32(98,75,52,255),24);
        Place(endDay.GetComponent<RectTransform>(),new Vector2(1,0),new Vector2(1,0),new Vector2(1,0),new Vector2(-45,42),new Vector2(430,60));
        reception.endDayButton=endDay;
        reception.endDayLabel=endDay.GetComponentInChildren<TMP_Text>(true);
        UnityEventTools.AddPersistentListener(endDay.onClick,reception.FinishDay);
        endDay.gameObject.SetActive(false);

        // 4) Text-only prologue reuses existing office background. CaseOpeningSequence gates first auto-visit.
        GameObject opener=new GameObject("CaseOpeningManager");
        CaseOpeningSequence opening=opener.AddComponent<CaseOpeningSequence>();
        opening.dialogue=dialogue;opening.door=reception;
        GameObject black=Panel("OpeningSequencePanel",root,Vector2.zero,new Vector2(1920,1080),new Color32(19,25,31,255));
        Place(black.GetComponent<RectTransform>(),Vector2.zero,Vector2.one,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        opening.introRoot=black;
        opening.curtainGroup=black.AddComponent<CanvasGroup>();
        MakeText("OpeningTitle",black.transform,"輿論與罪惡",new Vector2(0,205),new Vector2(1250,98),70,new Color32(232,219,196,255),TextAlignmentOptions.Center);
        opening.narrativeText=MakeText("OpeningNarration",black.transform,"",new Vector2(0,13),new Vector2(1310,142),37,new Color32(232,219,198,255),TextAlignmentOptions.Center);
        Button skip=MakeButton("SkipOpeningButton",black.transform,"略過序章",new Vector2(765,425),new Vector2(230,56),new Color32(70,78,81,255),23);
        Place(skip.GetComponent<RectTransform>(),new Vector2(1,1),new Vector2(1,1),new Vector2(1,1),new Vector2(-45,-48),new Vector2(225,55));
        UnityEventTools.AddPersistentListener(skip.onClick,opening.SkipOpening);
        GameObject dispatch=Panel("DispatchFilePanel",black.transform,new Vector2(0,-4),new Vector2(950,630),Color.white);
        Image dispatchImg=dispatch.GetComponent<Image>();dispatchImg.sprite=Sprite("DispatchPaper.png");dispatchImg.type=Image.Type.Simple;
        MakeText("DispatchHeader",dispatch.transform,"市警局  ·  案件派遣通知",new Vector2(0,238),new Vector2(760,65),38,new Color32(65,57,49,255),TextAlignmentOptions.Center);
        MakeText("DispatchText",dispatch.transform,"案件：失蹤人口調查\n\n失蹤者：蘇晚晴｜小鎮診所護理師\n\n失蹤約一週，案件尚未查明。\n\n市警局派遣探長接手調查。",new Vector2(0,25),new Vector2(770,330),29,new Color32(75,64,51,255),TextAlignmentOptions.TopLeft);
        Button begin=MakeButton("StartInvestigationButton",dispatch.transform,"開始調查",new Vector2(0,-244),new Vector2(320,68),new Color32(111,81,55,255),28);
        UnityEventTools.AddPersistentListener(begin.onClick,opening.EnterOffice);
        opening.dispatchPanel=dispatch;dispatch.SetActive(false);
        black.transform.SetAsLastSibling();

        // 5) Narration is not a 'person'. Update labels dynamically and keep existing R/J.
        CaseNarrationStyle presentation=dialogue.gameObject.AddComponent<CaseNarrationStyle>();
        presentation.dialogue=dialogue;presentation.speakerLabel=dialogue.speakerText;
        GameObject endPanel=dialogue.interviewEndPanel;
        if(endPanel!=null)
        {
            CaseInterviewEndLabel end=endPanel.AddComponent<CaseInterviewEndLabel>();end.dialogue=dialogue;
            foreach(TMP_Text t in endPanel.GetComponentsInChildren<TMP_Text>(true))
                if(t.text.Contains("克萊兒") || t.text.Contains("訪談完成") || t.text.Contains("訪談已")) {end.heading=t;break;}
        }
        CaseStatFirstHint stats=dialogue.gameObject.AddComponent<CaseStatFirstHint>();stats.dialogue=dialogue;
        // Keep existing HUD but use a more compact, consistent presentation.
        GameObject rep=Find(root,"ReputationHUD"), just=Find(root,"JusticeHUD");
        SetHUD(rep,true);SetHUD(just,false);
        GameObject toast=Find(root,"CaseFeedbackToast");
        if(toast!=null)
        {
            Image image=toast.GetComponent<Image>();if(image!=null)image.color=new Color32(34,45,53,230);
            Place(toast.GetComponent<RectTransform>(),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-140),new Vector2(850,90));
            TMP_Text t=FindText(toast.transform,"ToastText");if(t!=null){t.fontSize=23;SetCenter(t.rectTransform,Vector2.zero,new Vector2(805,78));}
        }
        if(flow.flowStatusText!=null)flow.flowStatusText.gameObject.SetActive(false);
        GameObject fly=Find(root,"ClueFlyingCard");if(fly!=null)fly.transform.SetAsLastSibling();
        black.transform.SetAsLastSibling();
        // The edit-time scene stays unobstructed; Awake activates the opening at runtime.
        black.SetActive(false);
        EditorUtility.SetDirty(flow);EditorUtility.SetDirty(opening);EditorUtility.SetDirty(notebook);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("已安裝到共編場景", "序章、門口接待、暫代美術音效、電腦人物紀錄及證物檔案已建立。\n\nScene 備份："+backup+"\n\n請 Play 檢查，再到 GitHub Desktop 檢視 Changes。", "開始測試");
    }

    private static void SetHUD(GameObject go,bool left)
    {
        if(go==null)return;
        Place(go.GetComponent<RectTransform>(),new Vector2(left?0:1,1),new Vector2(left?0:1,1),new Vector2(left?0:1,1),new Vector2(left?26:-26,-23),new Vector2(400,103));
        Image img=go.GetComponent<Image>();if(img!=null)img.color=new Color32(28,43,52,236);
        TMP_Text t=FindText(go.transform,left?"ReputationText":"JusticeText");if(t!=null){t.fontSize=44;SetCenter(t.rectTransform,Vector2.zero,new Vector2(378,83));}
        TMP_Text d=FindText(go.transform,left?"ReputationDeltaText":"JusticeDeltaText");if(d!=null){d.fontSize=29;SetCenter(d.rectTransform,new Vector2(0,-101),new Vector2(345,55));}
    }
    private static AudioClip Clip(string filename) { return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioPath+filename); }
    private static Sprite Sprite(string filename)
    {
        string path=ArtPath+filename;
        TextureImporter ti=AssetImporter.GetAtPath(path) as TextureImporter;
        if(ti!=null && ti.textureType!=TextureImporterType.Sprite)
        {ti.textureType=TextureImporterType.Sprite;ti.alphaIsTransparency=true;ti.SaveAndReimport();}
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static TMP_FontAsset FindFont()
    {
        string[] ids=AssetDatabase.FindAssets("NotoSansTC t:TMP_FontAsset");
        if(ids.Length==0)ids=AssetDatabase.FindAssets("Noto t:TMP_FontAsset");
        return ids.Length==0?TMP_Settings.defaultFontAsset:AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(ids[0]));
    }
    private static GameObject Find(Transform root,string name)
    {
        if(root==null)return null;
        if(root.name==name)return root.gameObject;
        foreach(Transform t in root) {GameObject found=Find(t,name);if(found!=null)return found;}
        return null;
    }
    private static TMP_Text FindText(Transform root,string name)
    {GameObject go=Find(root,name);return go!=null?go.GetComponent<TMP_Text>():null;}
    private static void Place(RectTransform rt,Vector2 min,Vector2 max,Vector2 pivot,Vector2 pos,Vector2 size)
    {if(rt==null)return;rt.anchorMin=min;rt.anchorMax=max;rt.pivot=pivot;rt.anchoredPosition=pos;rt.sizeDelta=size;rt.localScale=Vector3.one;}
    private static void SetCenter(RectTransform rt,Vector2 pos,Vector2 size)
    {Place(rt,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),pos,size);}
    private static GameObject Panel(string name,Transform parent,Vector2 pos,Vector2 size,Color color)
    {
        GameObject obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        obj.transform.SetParent(parent,false);SetCenter(obj.GetComponent<RectTransform>(),pos,size);
        Image img=obj.GetComponent<Image>();img.color=color;
        return obj;
    }
    private static TMP_Text MakeText(string name,Transform parent,string s,Vector2 pos,Vector2 size,float sizeFont,Color color,TextAlignmentOptions alignment)
    {
        GameObject obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent,false);SetCenter(obj.GetComponent<RectTransform>(),pos,size);
        TextMeshProUGUI tmp=obj.GetComponent<TextMeshProUGUI>();tmp.text=s;tmp.font=font;tmp.fontSize=sizeFont;tmp.color=color;
        tmp.alignment=alignment;tmp.overflowMode=TextOverflowModes.Truncate;tmp.raycastTarget=false;
        return tmp;
    }
    private static Button MakeButton(string name,Transform parent,string s,Vector2 pos,Vector2 size,Color color,int sizeFont)
    {
        GameObject obj=Panel(name,parent,pos,size,color);
        Button b=obj.AddComponent<Button>();b.targetGraphic=obj.GetComponent<Image>();
        TMP_Text t=MakeText("Label",obj.transform,s,Vector2.zero,new Vector2(size.x-16,size.y-8),sizeFont,new Color32(251,243,225,255),TextAlignmentOptions.Center);
        return b;
    }
    private static void Edge(Transform parent,string name,Vector2 pos,Vector2 size,Color color)
    {GameObject obj=Panel(name,parent,pos,size,color);obj.GetComponent<Image>().raycastTarget=false;}
    private static void ResizeText(Transform root,string name,Vector2 pos,Vector2 size,float fs,Color color)
    {
        TMP_Text t=FindText(root,name);if(t==null)return;
        SetCenter(t.rectTransform,pos,size);t.fontSize=fs;t.color=color;t.overflowMode=TextOverflowModes.Truncate;
    }
    private static void MoveButton(Transform root,string name,Vector2 pos,Vector2 size,int fs)
    {
        GameObject obj=Find(root,name);if(obj==null)return;
        SetCenter(obj.GetComponent<RectTransform>(),pos,size);
        TMP_Text t=obj.GetComponentInChildren<TMP_Text>(true);if(t!=null){t.fontSize=fs;SetCenter(t.rectTransform,Vector2.zero,new Vector2(size.x-12,size.y-7));}
    }
    private static TMP_InputField MakeInput(Transform parent,Vector2 pos,Vector2 size)
    {
        GameObject root=Panel("ArchiveSearchInput",parent,pos,size,new Color32(239,233,220,255));
        TMP_InputField input=root.AddComponent<TMP_InputField>();
        GameObject area=Panel("TextArea",root.transform,Vector2.zero,new Vector2(size.x-24,size.y-9),new Color(1,1,1,0));
        area.AddComponent<RectMask2D>();
        TMP_Text hint=MakeText("Placeholder",area.transform,"輸入姓名、地點或證詞關鍵字",Vector2.zero,new Vector2(size.x-46,size.y-12),24,new Color32(128,121,109,255),TextAlignmentOptions.MidlineLeft);
        TMP_Text val=MakeText("Text",area.transform,"",Vector2.zero,new Vector2(size.x-46,size.y-12),26,new Color32(53,52,45,255),TextAlignmentOptions.MidlineLeft);
        input.textViewport=area.GetComponent<RectTransform>();input.placeholder=hint;input.textComponent=(TextMeshProUGUI)val;
        input.lineType=TMP_InputField.LineType.SingleLine;
        return input;
    }
    private static RectTransform MakeScroll(Transform parent,string name,Vector2 pos,Vector2 size,bool items)
    {
        GameObject viewport=Panel(name,parent,pos,size,new Color(1,1,1,.025f));
        viewport.AddComponent<RectMask2D>();
        GameObject content=new GameObject("Content",typeof(RectTransform));content.transform.SetParent(viewport.transform,false);
        RectTransform rt=content.GetComponent<RectTransform>();
        rt.anchorMin=new Vector2(0,1);rt.anchorMax=new Vector2(1,1);rt.pivot=new Vector2(.5f,1);rt.anchoredPosition=Vector2.zero;rt.sizeDelta=Vector2.zero;
        if(items)
        {
            VerticalLayoutGroup layout=content.AddComponent<VerticalLayoutGroup>();
            layout.padding=new RectOffset(7,7,7,7);layout.spacing=7;layout.childAlignment=TextAnchor.UpperCenter;
            layout.childForceExpandWidth=true;layout.childForceExpandHeight=false;
            ContentSizeFitter fit=content.AddComponent<ContentSizeFitter>();fit.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        }
        ScrollRect scroll=viewport.AddComponent<ScrollRect>();scroll.viewport=viewport.GetComponent<RectTransform>();scroll.content=rt;
        scroll.horizontal=false;scroll.vertical=true;scroll.movementType=ScrollRect.MovementType.Clamped;
        return rt;
    }
    private static TMP_Text MakeScrollableText(Transform parent,string name,Vector2 pos,Vector2 size,float fontsize,Color color)
    {
        RectTransform content=MakeScroll(parent,name,pos,size,false);
        TMP_Text text=MakeText("Body",content,"",Vector2.zero,new Vector2(size.x-24,100),fontsize,color,TextAlignmentOptions.TopLeft);
        Place(text.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),Vector2.zero,new Vector2(-24,0));
        text.overflowMode=TextOverflowModes.Overflow;
        ContentSizeFitter fit=text.gameObject.AddComponent<ContentSizeFitter>();fit.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        ScrollRect scroll=content.parent.GetComponent<ScrollRect>();scroll.content=text.rectTransform;
        return text;
    }
}
#endif
