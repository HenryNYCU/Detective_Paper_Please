using System.Collections;
using TMPro;
using UnityEngine;

// 給第一次接觸遊戲的玩家明確、短暫的操作回饋。
[RequireComponent(typeof(CanvasGroup))]
public class CaseFeedbackToast : MonoBehaviour
{
    public static CaseFeedbackToast Instance { get; private set; }
    public TMP_Text messageText;
    public float defaultSeconds = 2.8f;
    private CanvasGroup group;
    private Coroutine routine;

    void Awake()
    {
        Instance = this;
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void TryShow(string message, float seconds = -1f)
    {
        if (Instance != null) Instance.Show(message, seconds);
        else Debug.Log("遊戲回饋：" + message);
    }

    public void Show(string message, float seconds = -1f)
    {
        if (messageText == null) return;
        messageText.text = message;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Fade(seconds > 0f ? seconds : defaultSeconds));
    }

    IEnumerator Fade(float seconds)
    {
        group.alpha = 1f;
        yield return new WaitForSecondsRealtime(seconds);
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - Mathf.Clamp01(t / 0.25f);
            yield return null;
        }
        group.alpha = 0f;
        routine = null;
    }
}
