using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance;

    private SelectablePart currentSelected;

    void Awake()
    {
        Instance = this;
    }

    public void SetSelected(SelectablePart newSelection)
    {
        if (currentSelected != null)
            currentSelected.Deselect();

        currentSelected = newSelection;
    }

    public void ClearSelection()
    {
        if (currentSelected != null)
        {
            currentSelected.Deselect();
            currentSelected = null;
        }
    }
}
