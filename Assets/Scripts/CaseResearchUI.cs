using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// UI_REFRESH_V2：電腦的資料搜尋與「案件問題」查證。
// 任意數量資料可送入查詢區；只有既定的 argument_time 可以依照現有劇本解鎖。
// 其它問題僅顯示「待查」；不可因玩家多按幾次便取得 E1～E6。
public class CaseResearchUI : MonoBehaviour
{
    [Header("新版電腦畫面")]
    public GameObject researchRoot;
    public GameObject oldCluePanel;
    public GameObject oldQueryPanel;
    public TMP_InputField searchInput;
    public RectTransform searchResultContent;
    public Button resultTemplate;
    public TMP_Text countText;
    public TMP_Text selectedEvidenceText;
    public TMP_Text resultDetailsText;
    public TMP_Text problemTitleText;
    public Button[] questionButtons;
    public TMP_Text[] questionButtonLabels;
    public Button verifyButton;
    public InvestigationLeadPopup leadPopup;

    private readonly HashSet<string> chosen = new HashSet<string>();
    private readonly List<Button> resultInstances = new List<Button>();
    private string lastSearch = "";
    private int activeQuestion;
    private float nextRefreshTime;
    private int lastClueCount = -1;
    private bool showedResearchHint;

    private readonly string[] titles = {
        "爭吵與失蹤的時間有關嗎？",
        "診所附近的警車為何出現？",
        "警方與謝家穀倉有什麼關係？",
        "鎮靜劑空瓶從哪裡來？"
    };

    void OnEnable()
    {
        if (researchRoot != null) researchRoot.SetActive(true);
        if (oldCluePanel != null) oldCluePanel.SetActive(false);
        if (oldQueryPanel != null) oldQueryPanel.SetActive(false);
        if (searchInput != null) searchInput.onValueChanged.AddListener(OnSearchChanged);
        RefreshAll();
        if (!showedResearchHint)
        {
            showedResearchHint = true;
            CaseFeedbackToast.TryShow("電腦查詢：點左側已收錄資料加入查證區，選擇右側案件問題，再按『比對已選資料』。", 4.5f);
        }
    }

    void OnDisable()
    {
        if (searchInput != null) searchInput.onValueChanged.RemoveListener(OnSearchChanged);
    }

    void Update()
    {
        // 若筆記本在電腦打開後加入新詞，搜尋列表也要更新。
        if (Time.unscaledTime < nextRefreshTime) return;
        nextRefreshTime = Time.unscaledTime + .35f;
        int n = CurrentOwnedCount();
        if (n != lastClueCount) RefreshAll();
    }

    private int CurrentOwnedCount()
    {
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null) return 0;
        int total = 0;
        foreach (CaseClueCatalog.Entry e in CaseClueCatalog.Entries)
            if (data.HasClue(e.id)) total++;
        return total;
    }

    public void AddClueToQuery(string clueID)
    {
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null || !data.HasClue(clueID)) return;
        if (chosen.Add(clueID))
        {
            CaseClueCatalog.Entry e = CaseClueCatalog.Find(clueID);
            CaseFeedbackToast.TryShow("已送往電腦查詢：" + (e != null ? e.title : clueID));
        }
        RefreshAll();
    }

    private void ToggleClue(string id)
    {
        if (!chosen.Add(id)) chosen.Remove(id);
        SetResult("已更新查證資料。請確認資料來源，再按『比對已選資料』。\n\n多條資料可以一起加入，不限制兩項。");
        RefreshAll();
    }

    private void OnSearchChanged(string value)
    {
        if (value == lastSearch) return;
        lastSearch = value;
        RefreshAll();
    }

    public void ChooseQuestion(int index)
    {
        if (index < 0 || index >= titles.Length) return;
        if (!QuestionVisible(index))
        {
            CaseFeedbackToast.TryShow("先從訪談取得相關線索，才能建立這個問題。");
            return;
        }
        activeQuestion = index;
        SetResult("已切換案件問題。請從左側加入與此問題相關的資料，再按『比對已選資料』。\n\n目前所有查詢均不會直接宣告誰是兇手。");
        RefreshAll();
    }

    public void ChooseQuestion0() { ChooseQuestion(0); }
    public void ChooseQuestion1() { ChooseQuestion(1); }
    public void ChooseQuestion2() { ChooseQuestion(2); }
    public void ChooseQuestion3() { ChooseQuestion(3); }

    private bool QuestionVisible(int i)
    {
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null) return i == 0;
        if (i == 0) return true;
        if (i == 1) return data.HasClue("police_car") || data.HasClue("grave_watch_record");
        if (i == 2) return data.HasClue("barn_cat") || data.HasClue("young_police_help");
        if (i == 3) return data.HasClue("sedative_bottle");
        return false;
    }

    public void CheckQuestion()
    {
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null)
        {
            SetResult("查證暫時無法使用：調查資料尚未載入。");
            return;
        }
        if (activeQuestion == 0)
        {
            if (!chosen.Contains("argument") || !chosen.Contains("night"))
            {
                SetResult("還需要把與『爭吵』及『失蹤當晚』有關的已收錄資料放入查證區。\n\n不必猜答案；先回訪談紀錄確認原文。");
                return;
            }
            bool first = data.UnlockLead("argument_time");
            SetResult("【找到值得追查的關係】\n爭吵時間與失蹤事件可能有關，但目前仍沒有獨立來源能確認。\n\n下一步：比對其他居民的說法。\n狀態：待查證（並非已證實）");
            if (first && leadPopup != null && leadPopup.gameObject.activeInHierarchy)
                leadPopup.ShowNewLead("確認爭吵與失蹤事件的時間關係");
            CaseFeedbackToast.TryShow(first ? "新調查方向已收錄進筆記本。" : "這項方向已記錄，可繼續查找其他來源。");
        }
        else if (activeQuestion == 1)
        {
            SetResult("【尚無法確認】\n目前掌握的警車目擊說法，仍須核對其他目擊時間及正式巡邏紀錄。\n\n查詢不會自動把轉述變成證物，也不會提前完成 E2。");
        }
        else if (activeQuestion == 2)
        {
            SetResult("【等待交叉驗證】\n若要確認穀倉線索，需要核對謝寶描述、鑰匙及後續實地發現。\n\n此時只記錄疑問，不會提前完成 E3。");
        }
        else
        {
            SetResult("【待核對來源】\n空瓶必須與診所領用紀錄及後巷線索交叉核對。\n\n取得空瓶不等於 E1 已完整成立。");
        }
    }

    public void ClearChosen()
    {
        chosen.Clear();
        RefreshAll();
    }

    private void SetResult(string message)
    {
        if (resultDetailsText != null) resultDetailsText.text = message;
    }

    private void RefreshAll()
    {
        lastClueCount = CurrentOwnedCount();
        RefreshResults();
        RefreshChosen();
        RefreshQuestions();
    }

    private void RefreshResults()
    {
        if (searchResultContent == null || resultTemplate == null) return;
        foreach (Button b in resultInstances) if (b != null) Destroy(b.gameObject);
        resultInstances.Clear();
        InvestigationDataManager data = InvestigationDataManager.Instance;
        int matches = 0;
        foreach (CaseClueCatalog.Entry e in CaseClueCatalog.Entries)
        {
            if (data == null || !data.HasClue(e.id)) continue;
            string filter = searchInput != null ? searchInput.text.Trim() : "";
            if (filter.Length > 0 && !e.title.Contains(filter) && !e.kind.Contains(filter) &&
                !data.GetClueSource(e.id).Contains(filter) && !e.reminder.Contains(filter)) continue;
            matches++;
            Button button = Instantiate(resultTemplate, searchResultContent, false);
            button.gameObject.SetActive(true);
            button.name = "Clue_" + e.id;
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = (chosen.Contains(e.id) ? "■ " : "□ ") + e.title +
                 "\n<size=72%><color=#AFC1C7>" + e.day + "  ·  " + e.kind + "</color></size>";
            string capturedId = e.id;
            button.onClick.AddListener(() => ToggleClue(capturedId));
            resultInstances.Add(button);
        }
        if (countText != null)
            countText.text = matches > 0 ? "找到 " + matches + " 筆已取得資料" : "沒有符合的已取得資料";
    }

    private void RefreshChosen()
    {
        if (selectedEvidenceText == null) return;
        StringBuilder b = new StringBuilder();
        if (chosen.Count == 0) b.Append("尚未加入資料。\n請點左側紀錄，或從下方筆記本送來。");
        else
        {
            b.Append("已加入 ").Append(chosen.Count).Append(" 項資料：\n");
            int shown = 0;
            foreach (CaseClueCatalog.Entry e in CaseClueCatalog.Entries)
            {
                if (!chosen.Contains(e.id)) continue;
                if (shown++ < 3) b.Append("• ").Append(e.title).Append("\n");
            }
            if (shown > 3) b.Append("…其餘 ").Append(shown - 3).Append(" 項已加入");
        }
        selectedEvidenceText.text = b.ToString();
    }

    private void RefreshQuestions()
    {
        for (int i = 0; i < 4; i++)
        {
            bool available = QuestionVisible(i);
            if (questionButtons != null && i < questionButtons.Length && questionButtons[i] != null)
            {
                questionButtons[i].gameObject.SetActive(available);
                Image image = questionButtons[i].GetComponent<Image>();
                if (image != null) image.color = i == activeQuestion ? new Color32(169, 123, 68, 255) : new Color32(62, 78, 89, 255);
            }
            if (questionButtonLabels != null && i < questionButtonLabels.Length && questionButtonLabels[i] != null)
                questionButtonLabels[i].text = titles[i];
        }
        if (!QuestionVisible(activeQuestion)) activeQuestion = 0;
        if (problemTitleText != null) problemTitleText.text = "目前問題：" + titles[activeQuestion];
        if (resultDetailsText != null && string.IsNullOrWhiteSpace(resultDetailsText.text))
            resultDetailsText.text = "這裡會說明資料是否足以回答問題，並保留缺少的查證方向。\n\n查證不會直接判定傳聞是真相。";
    }
}
