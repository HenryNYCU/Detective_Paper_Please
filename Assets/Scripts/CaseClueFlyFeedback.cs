using System.Collections;
using TMPro;
using UnityEngine;

// 點黃色底線 -> 生成小紙籤 -> 飛入螢幕下方筆記本拉把。
// 純視覺回饋，不會重複 AddClue 或改動劇本。
public class CaseClueFlyFeedback : MonoBehaviour
{
    public static CaseClueFlyFeedback Instance { get; private set; }
    public Canvas canvas;
    public RectTransform targetTab;
    public RectTransform flyingCard;
    public TMP_Text flyingLabel;
    public float duration = .58f;
    private Coroutine motion;

    void Awake()
    {
        Instance = this;
        if (flyingCard != null) flyingCard.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void TryPlay(string title, Vector2 screenPosition)
    {
        if (Instance != null) Instance.Play(title, screenPosition);
    }

    public void Play(string title, Vector2 screenPosition)
    {
        if (flyingCard == null || targetTab == null || canvas == null) return;
        if (motion != null) StopCoroutine(motion);
        flyingCard.gameObject.SetActive(true);
        flyingCard.SetAsLastSibling();
        if (flyingLabel != null) flyingLabel.text = "已記下  " + title;
        CaseExperienceAudio.TryPlay("note");
        motion = StartCoroutine(MoveCard(screenPosition));
    }

    IEnumerator MoveCard(Vector2 screenPosition)
    {
        RectTransform parent = flyingCard.parent as RectTransform;
        Camera eventCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 begin;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPosition, eventCamera, out begin))
            begin = Vector2.zero;
        Canvas.ForceUpdateCanvases();
        Vector2 destScreen = RectTransformUtility.WorldToScreenPoint(eventCamera, targetTab.position);
        Vector2 end;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, destScreen, eventCamera, out end);
        CanvasGroup group = flyingCard.GetComponent<CanvasGroup>();
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.Clamp01(t / Mathf.Max(.1f, duration));
            float eased = p * p * (3f - 2f * p);
            flyingCard.anchoredPosition = Vector2.Lerp(begin, end, eased) + Vector2.up * Mathf.Sin(p * Mathf.PI) * 45f;
            if (group != null) group.alpha = p < .77f ? 1f : Mathf.Clamp01((1f - p) / .23f);
            yield return null;
        }
        if (group != null) group.alpha = 1f;
        flyingCard.gameObject.SetActive(false);
        motion = null;
    }
}
