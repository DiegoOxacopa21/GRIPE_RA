using UnityEngine;

public class NPCModelLoader : MonoBehaviour
{
    public Transform modelParent;

    [Header("Ajustes de Escala")]
    [Tooltip("Déjalo en 1 para usar la escala exacta del Prefab. Cámbialo (ej. 0.1) si necesitas forzar un tamaño distinto.")]
    public float escalaGlobal = 1.0f;

    GameObject currentModel;
    Animator modelAnimator;
    Renderer[] modelRenderers;

    public void ApplyModel(GameObject modelPrefab)
    {
        if (modelParent == null)
        {
            UIManager.Instance?.Log("ERROR NPCModelLoader: Falta modelParent");
            return;
        }

        // borrar modelo anterior
        for (int i = modelParent.childCount - 1; i >= 0; i--)
            DestroyImmediate(modelParent.GetChild(i).gameObject);

        currentModel = Instantiate(modelPrefab, modelParent);
        currentModel.transform.localPosition = Vector3.zero;
        currentModel.transform.localRotation = Quaternion.identity;

        // --- CAMBIO CLAVE ---
        // Tomamos la escala original del Prefab y la multiplicamos por tu variable (1 por defecto)
        currentModel.transform.localScale = modelPrefab.transform.localScale * escalaGlobal;
        // --------------------

        modelAnimator = currentModel.GetComponentInChildren<Animator>();
        modelRenderers = currentModel.GetComponentsInChildren<Renderer>();
    }

    public Animator GetModelAnimator() => modelAnimator;
    public Renderer[] GetModelRenderers() => modelRenderers;
}