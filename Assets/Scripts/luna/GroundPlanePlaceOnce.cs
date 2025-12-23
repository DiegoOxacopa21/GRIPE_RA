using UnityEngine;
using Vuforia;

public class GroundPlanePlaceOnce : MonoBehaviour
{
    private ContentPositioningBehaviour contentPositioning;
    private bool placed = false;

    void Start()
    {
        contentPositioning = GetComponent<ContentPositioningBehaviour>();
    }

    void Update()
    {
        if (placed)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            placed = true;
            Invoke(nameof(LockPlacement), 0.1f);
        }
    }

    void LockPlacement()
    {
        contentPositioning.enabled = false;
        gameObject.SetActive(false);
    }
}
