
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class InvestigationLeadPopup : MonoBehaviour
{
    [Header("提示文字")]
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    [Header("動畫時間")]
    public float displaySeconds = 3f;

    private CanvasGroup group;
    private RectTransform rect;
    private Vector2 originalPosition;
    private Coroutine animationRoutine;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        rect = GetComponent<RectTransform>();
        originalPosition = rect.anchoredPosition;

        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    void OnDisable()
    {
        if (group != null)
            group.alpha = 0f;

        animationRoutine = null;
    }

    public void ShowNewLead(string description)
    {
        Show("新增調查方向", description);
    }

    public void ShowAlreadyRecorded()
    {
        Show("調查方向已記錄", "這項發現已經保存於案件板。");
    }

    private void Show(string title, string description)
    {
        if (!gameObject.activeInHierarchy)
            return;

        titleText.text = title;
        descriptionText.text = description;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(PlayAnimation());
    }

    private IEnumerator PlayAnimation()
    {
        float timer = 0f;
        float fadeDuration = 0.3f;

        group.alpha = 0f;
        rect.anchoredPosition =
            originalPosition + Vector2.down * 20f;

        // 淡入並向上浮現
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(timer / fadeDuration);

            group.alpha = progress;

            rect.anchoredPosition = Vector2.Lerp(
                originalPosition + Vector2.down * 20f,
                originalPosition,
                progress
            );

            yield return null;
        }

        group.alpha = 1f;
        rect.anchoredPosition = originalPosition;

        yield return new WaitForSecondsRealtime(displaySeconds);

        // 淡出
        timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            group.alpha = 1f -
                Mathf.Clamp01(timer / fadeDuration);

            yield return null;
        }

        group.alpha = 0f;
        animationRoutine = null;
    }
}
