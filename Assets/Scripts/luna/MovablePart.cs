using UnityEngine;

public class MovablePart : MonoBehaviour
{
    public static bool movementEnabled = false;

    private Camera arCamera;
    private bool isDragging = false;
    private float distanceToCamera;

    void Start()
    {
        arCamera = Camera.main;
    }

    void Update()
    {
        if (InfoUI.Instance != null && InfoUI.Instance.panel.activeSelf)
        return;
        
        if (!movementEnabled || arCamera == null)
            return;

        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        Ray ray = arCamera.ScreenPointToRay(touch.position);
        RaycastHit hit;

        if (touch.phase == TouchPhase.Began)
        {
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == transform)
                {
                    isDragging = true;
                    distanceToCamera = Vector3.Distance(arCamera.transform.position, transform.position);
                    InAppConsole.Instance.Log("Tocando: " + gameObject.name);
                }
            }
        }
        else if (touch.phase == TouchPhase.Moved && isDragging)
        {
            Vector3 newPos = arCamera.ScreenToWorldPoint(
                new Vector3(touch.position.x, touch.position.y, distanceToCamera)
            );

            transform.position = newPos;
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            isDragging = false;
        }
    }
}
