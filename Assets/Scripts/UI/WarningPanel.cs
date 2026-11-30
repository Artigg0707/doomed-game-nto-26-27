using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WarningPanel : MonoBehaviour
{
    public static WarningPanel Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button okButton;

    private System.Action onConfirmed;

    void Awake()
    {
        Instance = this;

        if (okButton != null)
            okButton.onClick.AddListener(Hide);

        if (panel != null)
            panel.SetActive(false);
    }

    public void Show(string message, System.Action afterConfirmed = null)
    {
        if (panel == null || messageText == null)
            return;

        messageText.text = message;
        onConfirmed = afterConfirmed;
        panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel == null)
            return;

        panel.SetActive(false);
        var callback = onConfirmed;
        onConfirmed = null;
        callback?.Invoke();
    }
}
