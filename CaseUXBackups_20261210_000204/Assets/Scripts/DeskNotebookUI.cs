using System.Text;
using TMPro;
using UnityEngine;

// 放在 Canvas 的獨立物件；桌中央筆記本使用 OpenNotebook 按鈕開啟。
// 不會改寫電腦的原始訪談、查證與新手教學。
public class DeskNotebookUI : MonoBehaviour
{
    [Header("桌面中央筆記本")]
    public GameObject notebookHotspot;
    public GameObject notebookPanel;
    public TMP_Text notebookPagesText;
    public TMP_Text pageHintText;

    [Header("排版")]
    public int visibleEntriesPerPage = 4;

    private int currentPage;
    private readonly System.Collections.Generic.List<CaseClueCatalog.Entry> visible =
        new System.Collections.Generic.List<CaseClueCatalog.Entry>();

    void Awake()
    {
        if (notebookPanel != null) notebookPanel.SetActive(false);
        if (notebookHotspot != null) notebookHotspot.SetActive(false);
    }

    // 訪談結束才顯示桌上可點範圍；不要讓玩家在談話期間打斷對話。
    public void UnlockNotebook()
    {
        if (notebookHotspot != null) notebookHotspot.SetActive(true);
    }

    public void LockNotebook()
    {
        if (notebookHotspot != null) notebookHotspot.SetActive(false);
        CloseNotebook();
    }

    public void OpenNotebook()
    {
        if (notebookPanel == null || notebookPagesText == null) return;
        notebookPanel.SetActive(true);
        currentPage = 0;
        RebuildEntries();
        RenderPage();
        CaseFeedbackToast.TryShow("筆記本保存你已收集的資訊；看到的說法不代表已經查證。", 4f);
    }

    public void CloseNotebook()
    {
        if (notebookPanel != null) notebookPanel.SetActive(false);
    }

    public void NextPage()
    {
        if (visible.Count == 0) return;
        int pageCount = Mathf.Max(1, Mathf.CeilToInt((float)visible.Count / Mathf.Max(1, visibleEntriesPerPage)));
        currentPage = Mathf.Min(pageCount - 1, currentPage + 1);
        RenderPage();
    }

    public void PreviousPage()
    {
        currentPage = Mathf.Max(0, currentPage - 1);
        RenderPage();
    }

    public void RefreshNotebook()
    {
        if (notebookPanel == null || !notebookPanel.activeSelf) return;
        RebuildEntries();
        RenderPage();
    }

    private void RebuildEntries()
    {
        visible.Clear();
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null) return;
        foreach (CaseClueCatalog.Entry entry in CaseClueCatalog.Entries)
            if (data.HasClue(entry.id)) visible.Add(entry);
    }

    private void RenderPage()
    {
        if (notebookPagesText == null) return;
        int perPage = Mathf.Max(1, visibleEntriesPerPage);
        int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)visible.Count / perPage));
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);

        StringBuilder b = new StringBuilder();
        b.Append("<color=#66513F>案件 001  /  已收集的證詞與線索</color>\n\n");
        if (visible.Count == 0)
        {
            b.Append("還沒有收錄資料。\n\n訪談結束後，打開左側電腦，點擊逐字稿的黃色底線。\n");
        }
        else
        {
            InvestigationDataManager data = InvestigationDataManager.Instance;
            for (int i = currentPage * perPage; i < Mathf.Min(visible.Count, (currentPage + 1) * perPage); i++)
            {
                CaseClueCatalog.Entry e = visible[i];
                b.Append("<b>").Append(e.title).Append("</b>\n");
                b.Append("<size=80%><color=#816B55>").Append(e.day).Append(" ・ ").Append(e.kind)
                 .Append(" ・ 來源：").Append(data.GetClueSource(e.id)).Append("</color></size>\n");
                b.Append(e.reminder).Append("\n\n");
            }
        }
        notebookPagesText.text = b.ToString();
        if (pageHintText != null)
            pageHintText.text = string.Format("{0}／{1} 頁  ・  已收集 {2} 條  ・  使用左右翻頁", currentPage + 1, totalPages, visible.Count);
    }
}
