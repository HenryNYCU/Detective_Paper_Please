#if UNITY_EDITOR
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine.Events;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class CaseV51UXRepair
{
    const string ScenePath = "Assets/Scenes/DialoguePrototype共編.unity";
    const string Marker = "CaseV51UXAdjusted";

    [MenuItem("Tools/輿論與罪惡/09 修正 V5 筆記本拖動與桌面引導")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("請先退出 Play", "必須先停止播放模式，才能修改場景。", "好"); return;
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            EditorUtility.DisplayDialog("請開啟共編場景", "請先開啟 Assets/Scenes/DialoguePrototype共編.unity。", "好"); return;
        }
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) { EditorUtility.DisplayDialog("無法套用", "找不到 Canvas。", "好"); return; }
        Transform canvas = canvasGo.transform;
        if (canvas.Find(Marker) != null)
        {
            EditorUtility.DisplayDialog("已套用", "V5.1 的 UI 修正已套用，不會再重複建立。", "好"); return;
        }
        Transform root = canvas.Find("CaseV5Desktop");
        Transform notebookRoot = canvas.Find("DeskNotebookPanel");
        Transform guideRoot = canvas.Find("CaseV5TutorialOverlay");
        if (root == null || notebookRoot == null || guideRoot == null)
        {
            EditorUtility.DisplayDialog("缺少 V5 物件", "尚未找到 CaseV5Desktop、DeskNotebookPanel 或 CaseV5TutorialOverlay。請確認已執行 Tools／08。", "好");return;
        }
        Transform face = notebookRoot.Find("CaseV5NotebookFace");
        CaseV5NotebookUI notebookUI = face == null ? null : face.GetComponent<CaseV5NotebookUI>();
        DeskNotebookUI notebookCtrl = UnityEngine.Object.FindFirstObjectByType<DeskNotebookUI>(FindObjectsInactive.Include);
        CaseV5Guide guide = guideRoot.GetComponent<CaseV5Guide>();
        if (face == null || notebookUI == null || notebookCtrl == null || guide == null)
        {
            EditorUtility.DisplayDialog("無法套用", "V5 筆記本或教學組件不完整，本工具不會強制修改。", "好");return;
        }
        string backupDir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "CaseExperienceBackups_V5_1");
        Directory.CreateDirectory(backupDir);
        string backupFile = Path.Combine(backupDir, "DialoguePrototype共編_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".unity");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        File.Copy(Path.Combine(Path.GetDirectoryName(Application.dataPath), scene.path), backupFile, true);
        Undo.RegisterFullObjectHierarchyUndo(canvasGo, "V5.1 可拖曳筆記本與桌面提示調整");

        // 1. Larger notebook, default height leaves the search bar accessible.
        RectTransform shell = notebookRoot.GetComponent<RectTransform>();
        shell.anchorMin = shell.anchorMax = shell.pivot = new Vector2(.5f, .5f);
        shell.sizeDelta = new Vector2(1510f, 580f);
        shell.anchoredPosition = new Vector2(0f, -245f);
        notebookCtrl.openY = -245f;
        notebookCtrl.slidingPanel = shell;
        RectTransform faceRect = face.GetComponent<RectTransform>();
        faceRect.anchoredPosition = Vector2.zero;
        faceRect.sizeDelta = new Vector2(1490f, 570f);
        Move(face, "NotebookTitle", 0, 225, 1270, 46);
        Move(face, "NotebookPages", -210, -241, 760, 36);
        Move(face, "NotebookPrevious", 505, -241, 66, 37);
        Move(face, "NotebookNext", 585, -241, 66, 37);
        for (int i = 0; i < 5; i++) Move(face, "NotebookCategory_" + i, -560 + i * 278, 172, 210, 40);

        // Three rows of actual keyword buttons, rather than a half-hidden bottom shelf.
        Button[] oldButtons = notebookUI.wordButtons;
        Button[] newButtons = new Button[12];
        for (int i = 0; i < newButtons.Length; i++)
        {
            Button b = oldButtons != null && i < oldButtons.Length ? oldButtons[i] : null;
            if (b == null)
            {
                b = CreateKeyword(face, i, oldButtons != null && oldButtons.Length > 0 ? oldButtons[0] : null);
            }
            RectTransform r = b.GetComponent<RectTransform>();
            r.anchoredPosition = new Vector2(-487 + (i % 4) * 316, 90 - (i / 4) * 92);
            r.sizeDelta = new Vector2(296f, 65f);
            newButtons[i] = b;
        }
        notebookUI.wordButtons = newButtons;

        // A visible draggable top grab strip; does not interfere with keyword buttons.
        Transform grabExisting = face.Find("NotebookDragStrip");
        GameObject grab = grabExisting != null ? grabExisting.gameObject : new GameObject("NotebookDragStrip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        if (grabExisting == null) grab.transform.SetParent(face, false);
        RectTransform grabRect = grab.GetComponent<RectTransform>();
        grabRect.anchorMin = grabRect.anchorMax = grabRect.pivot = new Vector2(.5f, .5f);
        grabRect.anchoredPosition = new Vector2(0, 270);
        grabRect.sizeDelta = new Vector2(480, 30);
        Image grabImage = grab.GetComponent<Image>();
        grabImage.color = new Color32(112, 88, 63, 240); grabImage.raycastTarget = true;
        TMP_Text label = grab.GetComponentInChildren<TMP_Text>();
        if (label == null)
        {
            GameObject labelGo = new GameObject("DragHint", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(grab.transform, false);
            label = labelGo.GetComponent<TextMeshProUGUI>();
            TMP_Text title = face.Find("NotebookTitle")?.GetComponent<TMP_Text>();
            if (title != null) label.font = title.font;
            label.fontSize = 19;
            label.text = "⇅  按住此處上下拖曳筆記本";
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color32(250, 241, 225, 255);
            label.raycastTarget = false;
            RectTransform lr = label.GetComponent<RectTransform>();
            lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one;
            lr.offsetMin = lr.offsetMax = Vector2.zero;
        }
        CaseV51NotebookDragHandle handle = grab.GetComponent<CaseV51NotebookDragHandle>();
        if (handle == null) handle = grab.AddComponent<CaseV51NotebookDragHandle>();
        handle.notebook = notebookCtrl; handle.notebookPanel = shell;
        handle.minOpenY = -315f; handle.maxOpenY = 125f;

        // 2. A tutorial callout that does not sit over the computer's close button.
        Transform bubble = guideRoot.Find("TutorialCallout");
        if (bubble != null)
        {
            RectTransform br = bubble.GetComponent<RectTransform>();
            br.anchoredPosition = new Vector2(255f, 300f);
            br.sizeDelta = new Vector2(650f, 174f);
        }
        CaseV51TutorialRaycastFilter filter = guideRoot.GetComponent<CaseV51TutorialRaycastFilter>();
        if (filter == null) filter = guideRoot.gameObject.AddComponent<CaseV51TutorialRaycastFilter>();
        filter.skipButton = guide.skipButton == null ? null : guide.skipButton.GetComponent<RectTransform>();

        // 3. Desktop shortcuts stay clickable and their public actions remain wired.
        CaseV5DesktopUI desktop = root.GetComponent<CaseV5DesktopUI>();
        if (desktop != null)
        {
            Image background = root.GetComponent<Image>();
            if (background != null) background.raycastTarget = true; // clicks do not leak to the office behind the desktop
            EnsureClick(desktop.filesIcon, desktop.OpenFiles);
            EnsureClick(desktop.gaagleIcon, desktop.OpenGaagle);
            EnsureClick(desktop.photosIcon, desktop.OpenPhotos);
            EnsureClick(desktop.leadsIcon, desktop.OpenLeads);
            EditorUtility.SetDirty(desktop);
        }

        // 4. Fix the title whose left edge extended beyond the desktop background.
        Move(root, "SystemTitle", -410f, 415f, 800f, 54f);
        Transform taskbar = root.Find("Taskbar");
        if (taskbar != null) Move(taskbar, "TaskbarLabel", -275f, 0, 1060f, 60f);

        GameObject marker = new GameObject(Marker, typeof(RectTransform));
        marker.transform.SetParent(canvas, false);
        marker.SetActive(false);
        EditorUtility.SetDirty(notebookUI); EditorUtility.SetDirty(notebookCtrl);
        EditorUtility.SetDirty(guide); EditorUtility.SetDirty(filter);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("V5.1 介面修正已儲存", "已備份場景：\n" + backupFile + "\n\n筆記本現在可以從上緣拉片上下拖曳；預設位置不遮住 Gaagle 搜尋欄。桌面標題與教學遮擋亦已調整。\n\n實際互動請進 Play 測試。", "完成");
    }

    static void EnsureClick(Button button, UnityAction action)
    {
        if (button == null) return;
        button.interactable = true;
        if (button.image != null) button.image.raycastTarget = true;
        // Do not overwrite an existing event installed by V5 or adjusted by a teammate.
        if (button.onClick.GetPersistentEventCount() == 0)
            UnityEventTools.AddPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }
    static Button CreateKeyword(Transform parent, int i, Button template)
    {
        GameObject go = new GameObject("Keyword_" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>(); img.color = new Color32(236, 227, 205, 255); img.raycastTarget = true;
        Button b = go.GetComponent<Button>(); b.targetGraphic = img;
        GameObject textGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        TextMeshProUGUI label = textGo.GetComponent<TextMeshProUGUI>();
        if (template != null)
        {
            TMP_Text prior = template.GetComponentInChildren<TMP_Text>();
            if (prior != null) { label.font = prior.font; label.fontSize = prior.fontSize; }
        }
        if (label.font == null) label.font = TMP_Settings.defaultFontAsset;
        label.fontSize = Mathf.Max(18, label.fontSize);
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        RectTransform lr = label.rectTransform;
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one;
        lr.offsetMin = new Vector2(9, 5); lr.offsetMax = new Vector2(-9, -5);
        return b;
    }
    static void Move(Transform parent, string name, float x, float y, float w, float h)
    {
        Transform t = parent.Find(name);
        if (t == null) return;
        RectTransform r = t.GetComponent<RectTransform>();
        if (r == null) return;
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(w, h);
    }
}
#endif
