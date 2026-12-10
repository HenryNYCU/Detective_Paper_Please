
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class VisitTranscriptRecorder : MonoBehaviour
{
    [Header("訪談紀錄顯示位置")]
    public TMP_Text transcriptText;

    private class RecordEntry
    {
        public string visitId;
        public string speaker;
        public string content;
        public bool isHeader;
    }

    private readonly List<RecordEntry> records =
        new List<RecordEntry>();

    private string activeVisitId = "";

    // 開始一位居民的新訪談
    public void BeginVisit(VisitData visit)
    {
        if (visit == null)
            return;

        activeVisitId = visit.visitId;
        // CASE_EXPERIENCE_V4：將玩家實際經歷的訪談存到查閱檔案。
        CaseVisitArchive.Begin(visit);

        records.Add(new RecordEntry
        {
            visitId = activeVisitId,
            speaker = "",
            content = "Day " + visit.day +
                      "｜" + visit.displayName + "訪談紀錄",
            isHeader = true
        });

        RefreshTranscript();
    }

    // 收錄居民或探長實際說出的對話
    public void RecordDialogue(string speaker, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return;

        CaseVisitArchive.Record(speaker, content);
        records.Add(new RecordEntry
        {
            visitId = activeVisitId,
            speaker = speaker,
            content = content,
            isHeader = false
        });

        RefreshTranscript();
    }

    // 將紀錄顯示在訪談文件
    private void RefreshTranscript()
    {
        if (transcriptText == null)
            return;

        StringBuilder builder = new StringBuilder();

        builder.AppendLine("案件 001｜訪談紀錄");
        builder.AppendLine();

        foreach (RecordEntry entry in records)
        {
            if (entry.isHeader)
            {
                builder.AppendLine(
                    "──────────────────"
                );
                builder.AppendLine(entry.content);
                builder.AppendLine();
                continue;
            }

            if (entry.speaker != "旁白" && entry.speaker != "場景" && entry.speaker != "演出")
                builder.AppendLine("【" + entry.speaker + "】");

            string content = entry.content;

            // 克萊兒的三條新手教學線索      
        if (entry.visitId == "D1_Claire" &&
            entry.speaker == "克萊兒")
        {
            // 消息來源
            content = HighlightKeyword(
                content, "陳太太", "chen_rumor");

            // 原本的三條教學線索
            content = HighlightKeyword(
                content, "上週跟老婆吵架", "argument");

            content = HighlightKeyword(
                content, "失蹤那晚", "night");

            content = HighlightKeyword(
                content, "林先生", "husband");

            // 新增：診所外的警車
            content = HighlightKeyword(
                content,
                "診所門口停了台警車",
                "police_car");

            // 新增：書遠燒毀物品
            content = HighlightKeyword(
                content, "院子燒東西", "burning");
        }


            builder.AppendLine(content);
            builder.AppendLine();
        }

        transcriptText.text = builder.ToString();
        transcriptText.ForceMeshUpdate();
    }

    // 在原始證詞文字中加入可點擊的關鍵字
    private string HighlightKeyword(
        string content,
        string keyword,
        string clueID)
    {
        if (!content.Contains(keyword))
            return content;

        string highlighted =
            "<link=\"" + clueID + "\">" +
            "<color=#A66B20><u>" +
            keyword +
            "</u></color></link>";

        return content.Replace(keyword, highlighted);
    }
}
