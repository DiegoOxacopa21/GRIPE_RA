using UnityEngine;
using cakeslice;
public class SelectablePart : MonoBehaviour
{
    [Header("Info")]
    public string partName;
    [TextArea]
    public string description;

    private static SelectablePart currentSelected;

    private float lastTapTime;
    private const float doubleTapTime = 0.3f;

    private Camera arCamera;
    private Outline outline;

    void Start()
    {
        arCamera = Camera.main;

        outline = GetComponent<Outline>();
        if (outline != null)
            outline.enabled = false;
    }

    void Update()
    {
        if (InfoUI.Instance != null && InfoUI.Instance.panel.activeSelf)
        return;
        
        if (Input.touchCount != 1)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        float timeSinceLastTap = Time.time - lastTapTime;
        lastTapTime = Time.time;

        if (timeSinceLastTap > doubleTapTime)
            return;

        Ray ray = arCamera.ScreenPointToRay(touch.position);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform == transform)
            {
                Select();
            }
        }
    }

    public void Select()
    {
        if (currentSelected != null)
            currentSelected.Deselect();

        currentSelected = this;

        if (outline != null)
            outline.enabled = true;

        InfoUI.Instance.ShowInfo(partName, description);
    }

    public void Deselect()
    {
        if (outline != null)
            outline.enabled = false;
    }
}
