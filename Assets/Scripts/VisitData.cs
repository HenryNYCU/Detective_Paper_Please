
using System;
using UnityEngine;

public enum VisitNodeType
{
    Dialogue,
    Choice,
    End
}

public enum VisitChoiceTone
{
    Verify,       // 求證
    Empathy,      // 同理
    Forceful,     // 強硬
    FollowRumor   // 附和輿論
}

[Serializable]
public class VisitChoiceData
{
    [TextArea(2, 4)]
    public string text;

    public VisitChoiceTone tone;

    public int deltaR;
    public int deltaJ;

    public string setFlag;
    public string unlockClue;

    public bool countsAsRash;

    // 選擇後進入哪個對話節點
    public string nextNodeId;
}

[Serializable]
public class VisitNodeData
{
    // 每段對話的唯一編號
    public string nodeId;

    public VisitNodeType nodeType;

    public string speaker;

    [TextArea(3, 8)]
    public string text;

    // 一般對話結束後的下一段
    public string nextNodeId;

    // 選項節點使用
    public VisitChoiceData[] choices;
}

[CreateAssetMenu(
    fileName = "Visit_New",
    menuName = "輿論與罪惡/居民訪談資料"
)]
public class VisitData : ScriptableObject
{
    [Header("訪談基本資料")]
    public string visitId;

    [Range(1, 7)]
    public int day = 1;

    public string npcId;
    public string displayName;
    public Sprite portrait;

    [Header("對話流程")]
    public string startNodeId = "C01";
    public VisitNodeData[] nodes;

    public VisitNodeData GetNode(string id)
    {
        if (nodes == null)
            return null;

        foreach (VisitNodeData node in nodes)
        {
            if (node != null && node.nodeId == id)
                return node;
        }

        Debug.LogWarning(
            "找不到對話節點：" + id +
            "，訪談：" + visitId
        );

        return null;
    }
}
