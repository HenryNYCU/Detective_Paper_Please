using UnityEngine;

// The archive is a modal window. The v4 scene previously displayed it while
// the old computer and the slide-up notebook were still visible underneath.
// This component changes visibility only, never the archive records or scene story data.
public sealed class CaseArchiveModalFocus : MonoBehaviour
{
    public GameObject computerPanel;
    public GameObject boardPanel;
    public DeskNotebookUI notebook;
    private bool restoreComputer;

    private void OnEnable()
    {
        // Always put the archive above the rest of the desk Canvas.
        if (boardPanel != null) boardPanel.transform.SetAsLastSibling();
        if (computerPanel != null)
        {
            restoreComputer = computerPanel.activeSelf;
            if (restoreComputer) computerPanel.SetActive(false);
        }
        if (notebook != null && notebook.IsOpened)
            notebook.CloseNotebook();
    }

    private void OnDisable()
    {
        if (restoreComputer && computerPanel != null)
            computerPanel.SetActive(true);
        restoreComputer = false;
    }
}
