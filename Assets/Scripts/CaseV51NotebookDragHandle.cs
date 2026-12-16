using UnityEngine;
using UnityEngine.EventSystems;

// A detachable height controller for the V5 notebook. Story state is untouched.
public sealed class CaseV51NotebookDragHandle : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    public DeskNotebookUI notebook;
    public RectTransform notebookPanel;
    public float minOpenY = -315f;
    public float maxOpenY = 125f;
    private float pointerDownY;
    private float panelDownY;
    private bool dragging;

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragging = false;
        if (notebook == null || !notebook.IsOpened || notebookPanel == null) return;
        RectTransform parent = notebookPanel.parent as RectTransform;
        if (parent == null) return;
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position,
                eventData.pressEventCamera, out localPoint)) return;
        pointerDownY = localPoint.y;
        panelDownY = notebookPanel.anchoredPosition.y;
        dragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging || notebook == null || !notebook.IsOpened || notebookPanel == null) return;
        RectTransform parent = notebookPanel.parent as RectTransform;
        if (parent == null) return;
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position,
                eventData.pressEventCamera, out localPoint)) return;
        float newY = Mathf.Clamp(panelDownY + localPoint.y - pointerDownY, minOpenY, maxOpenY);
        notebookPanel.anchoredPosition = new Vector2(notebookPanel.anchoredPosition.x, newY);
        // The notebook remembers the height the player chose when reopened.
        notebook.openY = newY;
    }
}
