using UnityEngine;
using TMPro;

public class InfoUI : MonoBehaviour
{
    public static InfoUI Instance;

    public GameObject panel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void ShowInfo(string title, string description)
    {
        panel.SetActive(true);
        titleText.text = title;
        bodyText.text = description;
    }

    public void HideInfo()
    {
    panel.SetActive(false);

    if (SelectionManager.Instance != null)
        SelectionManager.Instance.ClearSelection();
    }
}
