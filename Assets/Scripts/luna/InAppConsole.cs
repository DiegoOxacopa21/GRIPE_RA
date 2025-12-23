using UnityEngine;
using TMPro;

public class InAppConsole : MonoBehaviour
{
    public static InAppConsole Instance;
    public TextMeshProUGUI consoleText;
    private string log = "";

    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void Log(string message)
    {
        log += message + "\n";
        consoleText.text = log;
    }

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    void HandleLog(string logString, string stackTrace, LogType type)
    {
        InAppConsole.Instance.Log(logString);
    }
}
