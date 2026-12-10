using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

// Purely a reading/search layer. Never modifies plot conditions or evidence E1-E6.
public static class CaseArchiveKeywords
{
    private struct Term
    {
        public readonly string text, id;
        public Term(string value, string clueId) { text=value; id=clueId; }
    }

    // Longer expressions first: no nested <link> tags, and no invented dialogue text.
    private static readonly Term[] Terms = {
        new Term("診所門口停了台警車","police_car"),
        new Term("失蹤當天晚上","night"),
        new Term("失蹤當晚","night"),
        new Term("失蹤那晚","night"),
        new Term("上週跟老婆吵架","argument"),
        new Term("鎮靜劑空瓶","sedative_bottle"),
        new Term("診所藥品領用紀錄","clinic_stock"),
        new Term("守夜紀錄","grave_watch_record"),
        new Term("燒毀草稿","burning"),
        new Term("院子燒東西","burning"),
        new Term("陳太太","chen_rumor"),
        new Term("林先生","husband"),
        new Term("警車","police_car"),
        new Term("吵架","argument"),
        new Term("爭吵","argument"),
        new Term("那晚","night"),
        new Term("失蹤那天","night"),
        new Term("燒東西","burning"),
        new Term("草稿","burning"),
        new Term("穀倉","barn_cat"),
        new Term("餵貓","barn_cat"),
        new Term("代班","police_substitute"),
        new Term("頂班","police_substitute"),
        new Term("巡邏紀錄","grave_watch_record"),
        new Term("領用紀錄","clinic_stock"),
    };
    private static readonly Regex Matcher = BuildPattern();
    private static readonly Dictionary<string, string> SearchAliases = new Dictionary<string, string> {
        {"argument","吵架"}, {"night","失蹤"}, {"husband","林先生"},
        {"chen_rumor","陳太太"}, {"police_car","警車"}, {"burning","燒"},
        {"barn_cat","穀倉"}, {"police_substitute","代班"},
        {"young_police_help","陳柏揚"}, {"sedative_bottle","鎮靜劑"},
        {"clinic_stock","領用紀錄"}, {"grave_watch_record","守夜"}
    };

    private static Regex BuildPattern()
    {
        var patterns=new List<string>();
        foreach (Term t in Terms) patterns.Add(Regex.Escape(t.text));
        return new Regex(string.Join("|",patterns.ToArray()),RegexOptions.Compiled);
    }

    public static bool IsPlainResearchNote(string id)
    {
        return id=="argument" || id=="night" || id=="husband" ||
               id=="chen_rumor" || id=="police_car" || id=="burning";
    }

    public static string SearchFor(string id)
    {
        string term;
        if (SearchAliases.TryGetValue(id,out term)) return term;
        CaseClueCatalog.Entry e=CaseClueCatalog.Find(id);
        return e==null ? id : e.title;
    }

    public static string Highlight(string original)
    {
        if (string.IsNullOrEmpty(original)) return "";
        int count=0;
        var occurrences=new Dictionary<string,int>();
        return Matcher.Replace(original, match => {
            if (count>=18) return match.Value;
            string id=null;
            foreach (Term t in Terms)
                if (t.text==match.Value) { id=t.id;break; }
            if (string.IsNullOrEmpty(id)) return match.Value;
            int prior;
            occurrences.TryGetValue(id,out prior);
            if (prior>=3) return match.Value;
            occurrences[id]=prior+1;
            count++;
            return "<link=\"casekw:" + id + "\"><color=#9D6128><u>" + match.Value + "</u></color></link>";
        });
    }
}
