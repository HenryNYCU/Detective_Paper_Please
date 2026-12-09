using System.Collections.Generic;
using UnityEngine;

// 夜晚「整理案件板」才歸檔，平常點選或閱讀筆記不會自動歸檔。
public class CaseEvidenceArchive : MonoBehaviour
{
    public static CaseEvidenceArchive Instance { get; private set; }

    private readonly HashSet<string> filedClueIDs = new HashSet<string>();
    public int FiledCount { get { return filedClueIDs.Count; } }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // 第一版先歸檔為「待查」，日後可加入玩家選擇真／偽／待查的畫面。
    public int FileCollectedCluesAsPending()
    {
        InvestigationDataManager data = InvestigationDataManager.Instance;
        if (data == null) return 0;
        int newlyFiled = 0;
        foreach (CaseClueCatalog.Entry entry in CaseClueCatalog.Entries)
        {
            if (data.HasClue(entry.id) && filedClueIDs.Add(entry.id))
                newlyFiled++;
        }
        Debug.Log("夜晚歸檔（待查）新增 " + newlyFiled + " 條");
        return newlyFiled;
    }

    public bool IsFiled(string clueID) { return filedClueIDs.Contains(clueID); }
}
