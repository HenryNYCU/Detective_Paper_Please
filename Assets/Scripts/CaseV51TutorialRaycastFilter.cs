using UnityEngine;
using UnityEngine.UI;

// The tutorial has its own upper Canvas. Let gameplay buttons beneath it receive clicks,
// while keeping the Skip button interactive. Avoids a fullscreen raycast blocker.
public sealed class CaseV51TutorialRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
{
    public RectTransform skipButton;
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (skipButton == null || !skipButton.gameObject.activeInHierarchy) return false;
        return RectTransformUtility.RectangleContainsScreenPoint(skipButton, screenPoint, eventCamera);
    }
}
