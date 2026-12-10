using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Only records text actually displayed in a VisitData; no inference or story unlocks.
public static class CaseVisitArchive
{
    public sealed class VisitLog
    {
        public string visitId, person, day;
        public bool completed, viewed;
        public readonly List<string> lines = new List<string>();
        public string PlainText { get { return string.Join("\n\n", lines.ToArray()); } }
    }

    private static readonly List<VisitLog> logs = new List<VisitLog>();
    private static VisitLog current;
    public static IReadOnlyList<VisitLog> Logs { get { return logs; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() { logs.Clear(); current = null; }

    public static void Begin(VisitData visit)
    {
        if (visit == null) return;
        current = new VisitLog { visitId = visit.visitId, person = visit.displayName, day = "Day " + visit.day };
        logs.Add(current);
    }

    public static void Record(string speaker, string content)
    {
        if (current == null || string.IsNullOrWhiteSpace(content)) return;
        string label = speaker == "旁白" || speaker == "場景" || speaker == "演出" ? "" : "【" + speaker + "】\n";
        current.lines.Add(label + content);
    }

    public static void Complete(VisitData visit)
    {
        if (visit == null) return;
        for (int i = logs.Count - 1; i >= 0; i--)
        {
            if (logs[i].visitId != visit.visitId || logs[i].completed) continue;
            logs[i].completed = true;
            int earlier = 0;
            foreach (VisitLog log in logs)
                if (log.completed && log.person == visit.displayName) earlier++;
            if (earlier > 1) CaseFeedbackToast.TryShow("新增訪談紀錄｜" + visit.displayName + "，可在電腦比較前後內容。", 3.4f);
            break;
        }
    }
}
