#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Layout-only v4.1 correction. Keeps all existing VisitData, scripted choices,
// R/J values, original scene objects and story flags intact.
public static class CaseExperienceLayoutRepair
{
    const string ScenePath = "Assets/Scenes/DialoguePrototype共編.unity";
    const string ArtPath = "Assets/Art/CaseExperience/";

    [MenuItem("Tools/輿論與罪惡/05 修正 v4 門框、筆記與重疊介面")]
    public static void Repair()
    {
        if (EditorApplication.isPlaying)
        { EditorUtility.DisplayDialog("請先停止 Play", "先按 Unity 頂端 Play 按鈕退出執行模式，再執行場景修復。", "好"); return; }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        { EditorUtility.DisplayDialog("場景不正確", "請先開啟 Assets/Scenes/DialoguePrototype共編.unity。", "好"); return; }
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null) { EditorUtility.DisplayDialog("停止", "找不到 Canvas。", "好"); return; }
        GameObject door=Find(canvas.transform,"DoorInteractionHotspot");
        GameObject notebook=Find(canvas.transform,"DeskNotebookPanel");
        GameObject tab=Find(canvas.transform,"NotebookDeskHotspot");
        GameObject computer=Find(canvas.transform,"ComputerPanel");
        GameObject board=Find(canvas.transform,"InvestigationBoardPanel");
        GameObject records=board==null?null:Find(board.transform,"CaseRecordsScreen");
        CaseVisitorDoorController ctl=UnityEngine.Object.FindFirstObjectByType<CaseVisitorDoorController>(FindObjectsInactive.Include);
        DeskNotebookUI noteUI=UnityEngine.Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
        if(door==null||notebook==null||tab==null||board==null||records==null||ctl==null||noteUI==null)
        { EditorUtility.DisplayDialog("尚未安裝完整 v4", "找不到 v4 的 DoorInteractionHotspot、DeskNotebookPanel 或 CaseRecordsScreen。\n請勿重跑舊版工具，先檢查目前場景。", "好"); return; }
        if(Find(canvas.transform,"CaseLayoutRepairTag")!=null)
        { EditorUtility.DisplayDialog("已修正過", "這個場景已經執行過 v4.1 版面修正，為避免重複修改，本次不再執行。", "好");return; }
        if(!EditorUtility.DisplayDialog("修正 v4 視覺介面", "將備份共編場景，修正門框白光、筆記本水平偏移及電腦視窗重疊。\n不改台詞、VisitData、數值或劇情條件。", "備份並修正", "取消"))return;
        if(!EditorSceneManager.SaveScene(scene))return;
        string project=Directory.GetParent(Application.dataPath).FullName;
        string backup=Path.Combine(project,"CaseExperienceBackups_v4_1_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        string output=Path.Combine(backup,ScenePath);
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        File.Copy(Path.Combine(project,ScenePath),output);

        // Existing code placed the notebook at X=275 instead of X=0.
        Place(notebook.GetComponent<RectTransform>(),new Vector2(.5f,0f),new Vector2(.5f,0f),new Vector2(.5f,0f),Vector2.zero,new Vector2(1020,545));
        noteUI.slidingPanel=notebook.GetComponent<RectTransform>();
        noteUI.openY=0f;
        // The opaque double page decorations concealed the new notebook texture.
        GameObject left=Find(notebook.transform,"LeftPaperPage"), right=Find(notebook.transform,"RightPaperPage");
        if(left!=null)left.SetActive(false);
        if(right!=null)right.SetActive(false);
        Place(tab.GetComponent<RectTransform>(),new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,8),new Vector2(350,66));

        // Align to the rendered right-hand door; use a faint, shaped alpha mask
        // rather than the hard full rectangle from v4.
        Place(door.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(820,-56),new Vector2(275,940));
        GameObject glow=Find(door.transform,"DoorOutlineGlow");
        if(glow!=null)
        {
            Place(glow.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(275,940));
            foreach(string n in new[]{"GlowTop","GlowLeft","GlowRight","GlowBottom"})
            {GameObject old=Find(glow.transform,n);if(old!=null)old.SetActive(false);}
            Image outline=glow.GetComponent<Image>();if(outline==null)outline=glow.AddComponent<Image>();
            outline.sprite=GetSprite("DoorGlowSoft.png");outline.color=Color.white;outline.raycastTarget=false;outline.type=Image.Type.Simple;
            ctl.doorGlowGroup=glow.GetComponent<CanvasGroup>();
        }
        GameObject wave=Find(door.transform,"KnockVisual");
        if(wave!=null)
        {
            Place(wave.GetComponent<RectTransform>(),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-65,-8),new Vector2(220,300));
            GameObject old=Find(wave.transform,"KnockPulse");if(old!=null)old.SetActive(false);
            Image ripple=wave.GetComponent<Image>();if(ripple==null)ripple=wave.AddComponent<Image>();
            ripple.sprite=GetSprite("DoorKnockRipples.png");ripple.color=Color.white;ripple.raycastTarget=false;
            ctl.knockWaveGroup=wave.GetComponent<CanvasGroup>();
        }
        // Resident stage should not be visible while waiting for a knock.
        GameObject resident=GameObject.Find("居民");
        if(resident!=null)ctl.residentStage=resident;

        // The old computer window remains open behind the full-size new archive.
        // Add a modal visibility controller so those panels cannot overlap.
        CaseArchiveModalFocus modal=records.GetComponent<CaseArchiveModalFocus>();
        if(modal==null)modal=records.AddComponent<CaseArchiveModalFocus>();
        modal.computerPanel=computer;
        modal.notebook=noteUI;
        modal.boardPanel=board;
        board.transform.SetAsLastSibling();

        // Flag on Canvas is intentionally not a visible UI element.
        GameObject tag=new GameObject("CaseLayoutRepairTag",typeof(RectTransform));
        tag.transform.SetParent(canvas.transform,false);
        tag.SetActive(false);
        EditorUtility.SetDirty(noteUI);EditorUtility.SetDirty(ctl);EditorUtility.SetDirty(modal);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("已完成 v4.1 修正","場景已備份："+backup+"\n\n請按 Play 測試：門上無硬白框，未點門前居民隱藏；筆記本置中，檔案開啟時舊電腦視窗暫時隱藏。", "開始測試");
    }

    static Sprite GetSprite(string filename)
    {
        string p=ArtPath+filename;
        TextureImporter ti=AssetImporter.GetAtPath(p) as TextureImporter;
        if(ti!=null && ti.textureType!=TextureImporterType.Sprite)
        { ti.textureType=TextureImporterType.Sprite;ti.alphaIsTransparency=true;ti.SaveAndReimport();}
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }
    static GameObject Find(Transform root,string n)
    {
        if(root==null)return null;
        if(root.name==n)return root.gameObject;
        foreach(Transform child in root)
        {GameObject g=Find(child,n);if(g!=null)return g;}
        return null;
    }
    static void Place(RectTransform rt,Vector2 amin,Vector2 amax,Vector2 pivot,Vector2 pos,Vector2 size)
    {
        if(rt==null)return;
        rt.anchorMin=amin;rt.anchorMax=amax;rt.pivot=pivot;rt.anchoredPosition=pos;
        rt.sizeDelta=size;rt.localScale=Vector3.one;
    }
}
#endif
