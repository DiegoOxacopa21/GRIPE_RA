using UnityEngine;
using TMPro;

public class MovementButton : MonoBehaviour
{
    public TextMeshProUGUI buttonText;
    private bool enabledMovement = false;

    public void ToggleMovement()
    {
        enabledMovement = !enabledMovement;

        MovablePart.movementEnabled = enabledMovement;

        buttonText.text = enabledMovement
            ? "Bloquear piezas"
            : "Activar movimiento";
    }
}
