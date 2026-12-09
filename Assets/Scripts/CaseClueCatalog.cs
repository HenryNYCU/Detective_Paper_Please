using System;
using System.Collections.Generic;

// 僅定義線索如何呈現，不改變原有的取得／查證條件。
public static class CaseClueCatalog
{
    [Serializable]
    public class Entry
    {
        public readonly string id;
        public readonly string title;
        public readonly string day;
        public readonly string kind;
        public readonly string reminder;

        public Entry(string id, string title, string day, string kind, string reminder)
        {
            this.id = id;
            this.title = title;
            this.day = day;
            this.kind = kind;
            this.reminder = reminder;
        }
    }

    // 「證詞」與「已驗證證據」必須區分，不能因為玩家點到黃色字就當作事實。
    public static readonly Entry[] Entries =
    {
        new Entry("argument", "上週跟老婆吵架", "Day 1", "轉述", "由克萊兒轉述陳太太的說法，仍需尋找原始來源。"),
        new Entry("night", "失蹤那晚", "Day 1", "時間", "對照其他居民所說的失蹤時間。"),
        new Entry("husband", "林先生", "Day 1", "人物", "被居民談論的人物，不等於已確認嫌疑。"),
        new Entry("chen_rumor", "陳太太", "Day 1", "消息來源", "克萊兒提到的傳聞來源。"),
        new Entry("police_car", "診所門口停了台警車", "Day 1", "轉述目擊", "克萊兒轉述王小姐的說法；先不要當成警方已證實的紀錄。"),
        new Entry("burning", "院子燒東西", "Day 1", "目擊說法", "克萊兒提及林先生焚燒物品，內容尚未查證。"),
        new Entry("barn_cat", "穀倉／餵貓", "Day 1", "待查證詞", "謝寶描述半夜有人前往穀倉餵貓，位置尚待確認。"),
        new Entry("police_substitute", "值班代班說法", "Day 1", "證詞", "老蔡提供當晚代班的說法，應與正式紀錄比對。"),
        new Entry("young_police_help", "陳柏揚主動幫忙", "Day 1", "證詞", "代班說法出自同事，不能直接證明當晚的行蹤。"),
        new Entry("sedative_bottle", "鎮靜劑空瓶", "Day 2", "證物", "沈醫生提供的實物，批號與領用紀錄仍待比對。"),
        new Entry("clinic_stock", "診所藥品領用紀錄", "Day 2", "紀錄", "需結合證物與後巷調查，才能補強 E1。"),
        new Entry("grave_watch_record", "守墓人當晚紀錄", "Day 2", "紀錄", "可與巡邏紀錄對照；尚不足以單獨完成 E2。")
    };

    public static Entry Find(string id)
    {
        foreach (Entry entry in Entries)
            if (entry.id == id) return entry;
        return null;
    }
}
