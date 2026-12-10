
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("對話介面")]
    public TMP_Text speakerText;
    public TMP_Text dialogueText;
    public GameObject continueIndicator;

    [Header("面板控制")]
    public GameObject dialoguePanel;
    public GameObject interviewEndPanel;
    public GameObject choicePanel;

    [Header("回答選項")]
    public Button choiceAButton;
    public Button choiceBButton;
    public Button choiceCButton;

    [Header("數值顯示")]
    public TMP_Text reputationText;
    public TMP_Text justiceText;

    [Header("數值變動動畫")]
    public StatChangePopup statChangePopup;

    [Header("打字速度")]
    [Range(5f, 100f)]
    public float charactersPerSecond = 30f;

    [Header("辦公室互動")]
    public OfficeInteraction officeInteraction;

    [Header("居民角色")]
    public GameObject residentPortrait;

    [Header("目前載入的訪談資料")]
    public VisitData currentVisit;

    [Header("訪談紀錄")]
    public VisitTranscriptRecorder transcriptRecorder;

    // 新版劇本初始數值
    private int reputation = 70;
    private int justice = 50;

    public int Reputation => reputation;
    public int Justice => justice;

    // 供每日結算、夜間選擇使用；一般對話的數值結算維持原樣。
    public void ApplyCaseStatChange(int deltaR, int deltaJ)
    {
        reputation += deltaR;
        justice += deltaJ;
        UpdateStatus();
        if (statChangePopup != null && (deltaR != 0 || deltaJ != 0))
            statChangePopup.Show(deltaR, deltaJ);
    }

    private enum DialoguePhase
    {
        Talking,
        Choosing,
        Complete
    }

    private DialoguePhase phase =
        DialoguePhase.Complete;

    private VisitNodeData currentNode;

    private int visibleCharacters = 0;
    private int totalCharacters = 0;

    private float typingTimer = 0f;
    private bool isTyping = false;

    // 避免點擊選項時，同一個滑鼠事件又跳過對話
    private int ignoreInputThroughFrame = -1;

    void Start()
    {
        SetupButton(choiceAButton, 0);
        SetupButton(choiceBButton, 1);
        SetupButton(choiceCButton, 2);

        UpdateStatus();

        if (currentVisit != null)
        {
            // CASE_EXPERIENCE_V4：序章完成後由玩家點門才開始 Day 1 的第一位訪客。
            if (!CaseOpeningSequence.ShouldDelayFirstVisit)
                BeginVisit(currentVisit);
        }
        else
        {
            Debug.LogError(
                "DialogueManager 尚未指定 Current Visit"
            );
        }
    }

    void SetupButton(Button button, int index)
    {
        if (button == null)
            return;

        button.onClick.AddListener(
            () => SelectChoice(index)
        );
    }

    // 開始指定居民的訪談
    public void BeginVisit(VisitData visit)
    {
        if (visit == null)
        {
            Debug.LogError("訪談資料不可為空");
            return;
        }

        currentVisit = visit;
        currentNode = null;
        
        // 開始記錄這位居民的訪談
        transcriptRecorder?.BeginVisit(visit);

        dialoguePanel.SetActive(true);
        interviewEndPanel.SetActive(false);
        choicePanel.SetActive(false);
        continueIndicator.SetActive(false);

        if (residentPortrait != null)
        {
            residentPortrait.SetActive(true);

            // 有正式角色圖片時，自動更換
            SpriteRenderer renderer =
                residentPortrait.GetComponent<SpriteRenderer>();

            if (renderer != null &&
                visit.portrait != null)
            {
                renderer.sprite = visit.portrait;
            }
        }

        ignoreInputThroughFrame =
            Time.frameCount + 1;

        UpdateStatus();

        GoToNode(visit.startNodeId);
    }

    void Update()
    {
        if (phase != DialoguePhase.Talking)
            return;

        if (Time.frameCount <=
            ignoreInputThroughFrame)
            return;

        bool enterPressed =
            Keyboard.current != null &&
            (
                Keyboard.current.enterKey.wasPressedThisFrame ||
                Keyboard.current.numpadEnterKey.wasPressedThisFrame
            );

        bool mouseClicked =
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame;

        if (enterPressed || mouseClicked)
        {
            OnContinuePressed();
            return;
        }

        if (!isTyping)
            return;

        typingTimer += Time.deltaTime;

        float interval =
            1f / charactersPerSecond;

        while (typingTimer >= interval &&
               visibleCharacters < totalCharacters)
        {
            typingTimer -= interval;
            visibleCharacters++;

            dialogueText.maxVisibleCharacters =
                visibleCharacters;
        }

        if (visibleCharacters >= totalCharacters)
        {
            FinishTyping();
        }
    }

    void OnContinuePressed()
    {
        // 打字途中：立即顯示完整句子
        if (isTyping)
        {
            FinishTyping();
            return;
        }

        if (currentNode == null)
            return;

        // 進入下一個對話節點
        GoToNode(currentNode.nextNodeId);
    }

    // 根據節點 ID 讀取資料
    void GoToNode(string nodeID)
    {
        if (string.IsNullOrWhiteSpace(nodeID))
        {
            CompleteInterview();
            return;
        }

        currentNode =
            currentVisit.GetNode(nodeID);

        if (currentNode == null)
        {
            Debug.LogError(
                "訪談缺少節點：" + nodeID
            );

            CompleteInterview();
            return;
        }
        
        // 記錄玩家真正聽到的居民證詞
       if (currentNode.nodeType == VisitNodeType.Dialogue)
       {
            string speaker = string.IsNullOrWhiteSpace(
                currentNode.speaker
            )
                ? currentVisit.displayName
                : currentNode.speaker;

            transcriptRecorder?.RecordDialogue(
                speaker,
                currentNode.text
            );
        }

        switch (currentNode.nodeType)
        {
            case VisitNodeType.Dialogue:

                phase = DialoguePhase.Talking;

                speakerText.text =
                    string.IsNullOrWhiteSpace(
                        currentNode.speaker
                    )
                    ? currentVisit.displayName
                    : currentNode.speaker;

                choicePanel.SetActive(false);

                StartDialogueLine(
                    currentNode.text ?? ""
                );

                break;

            case VisitNodeType.Choice:

                ShowChoices(currentNode);
                break;

            case VisitNodeType.End:

                CompleteInterview();
                break;
        }
    }

    // 顯示打字機效果
    void StartDialogueLine(string content)
    {
        dialogueText.text = content;

        dialogueText.maxVisibleCharacters =
            int.MaxValue;

        dialogueText.ForceMeshUpdate();

        totalCharacters =
            dialogueText.textInfo.characterCount;

        visibleCharacters = 0;
        typingTimer = 0f;
        isTyping = true;

        dialogueText.maxVisibleCharacters = 0;

        continueIndicator.SetActive(false);

        if (totalCharacters == 0)
        {
            FinishTyping();
        }
    }

    
    void FinishTyping()
    {
        if (!isTyping)
            return;

        // 停止打字機效果
        isTyping = false;

        // 完整顯示這句對話
        visibleCharacters = totalCharacters;

        dialogueText.maxVisibleCharacters =
            totalCharacters;

        // 顯示繼續提示
        // 等玩家按 Enter 或左鍵才進入下一個節點
        continueIndicator.SetActive(true);
    }


    // 依據 VisitData 顯示回答選項
    void ShowChoices(VisitNodeData node)
    {
        phase = DialoguePhase.Choosing;
        isTyping = false;

        speakerText.text =
            node.speaker ?? "";

        dialogueText.text =
            node.text ?? "";

        dialogueText.maxVisibleCharacters =
            int.MaxValue;

        continueIndicator.SetActive(false);

        choicePanel.SetActive(true);

        VisitChoiceData[] choices =
            node.choices;

        if (choices == null ||
            choices.Length == 0)
        {
            Debug.LogError(
                "選項節點沒有設定 Choices"
            );
            return;
        }

        if (choices.Length > 3)
        {
            Debug.LogWarning(
                "目前選項介面最多顯示 3 個回答"
            );
        }

        ConfigureChoiceButton(
            choiceAButton, choices, 0
        );

        ConfigureChoiceButton(
            choiceBButton, choices, 1
        );

        ConfigureChoiceButton(
            choiceCButton, choices, 2
        );
    }

    void ConfigureChoiceButton(
        Button button,
        VisitChoiceData[] choices,
        int index)
    {
        if (button == null)
        {
            if (index < choices.Length)
            {
                Debug.LogError(
                    "缺少第 " + (index + 1) +
                    " 個回答按鈕"
                );
            }

            return;
        }

        bool visible =
            index < choices.Length;

        button.gameObject.SetActive(visible);

        if (!visible)
            return;

        TMP_Text buttonText =
            button.GetComponentInChildren<TMP_Text>(true);

        if (buttonText != null)
        {
            buttonText.text =
                choices[index].text;
        }
    }

    // 玩家選擇其中一個回答
    void SelectChoice(int index)
    {
        if (phase != DialoguePhase.Choosing)
            return;

        VisitChoiceData[] choices =
            currentNode.choices;

        if (choices == null ||
            index < 0 ||
            index >= choices.Length)
            return;

        VisitChoiceData choice =
            choices[index];

        // 記錄玩家實際選擇的回答
        transcriptRecorder?.RecordDialogue(
            "你",
            choice.text
        );

        reputation += choice.deltaR;
        justice += choice.deltaJ;

        UpdateStatus();

        if (statChangePopup != null)
        {
            statChangePopup.Show(
                choice.deltaR,
                choice.deltaJ
            );
        }

        InvestigationDataManager data =
            InvestigationDataManager.Instance;

        if (data != null)
        {
            // 記錄劇情旗標
            if (!string.IsNullOrWhiteSpace(
                choice.setFlag))
            {
                data.SetFlag(choice.setFlag);
            }

            // 部分選項可以直接解鎖線索
            if (!string.IsNullOrWhiteSpace(
                choice.unlockClue))
            {
                data.AddClue(
                    choice.unlockClue,
                    currentVisit.displayName + "的證詞"
                );
            }
        }

        if (choice.countsAsRash)
        {
            Debug.Log(
                "草率回答標記：" +
                currentVisit.visitId
            );
        }

        choicePanel.SetActive(false);

        ignoreInputThroughFrame =
            Time.frameCount + 1;

        GoToNode(choice.nextNodeId);
    }

    void UpdateStatus()
    {
        reputation =
            Mathf.Clamp(reputation, 0, 100);

        justice =
            Mathf.Clamp(justice, 0, 100);

        reputationText.text =
            "聲譽值：" + reputation;

        justiceText.text =
            "公正值：" + justice;
    }

    void CompleteInterview()
    {
        phase = DialoguePhase.Complete;
        isTyping = false;

        continueIndicator.SetActive(false);
        choicePanel.SetActive(false);

        // 隱藏目前訪談的居民
        if (residentPortrait != null)
        {
            residentPortrait.SetActive(false);
        }

        dialoguePanel.SetActive(false);

        // 沿用原本的訪談結束動畫
        interviewEndPanel.SetActive(true);

        // 文件互動仍由 InterviewEndAnimation
        // 在完成退場後開放，不在這裡提前開放

        Debug.Log(
            "訪談完成：" +
            currentVisit.displayName +
            "，聲譽：" + reputation +
            "，公正：" + justice
        );
    }
}
