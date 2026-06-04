using UnityEngine;
using TMPro;

public class HideInteractionUI : MonoBehaviour
{
    public static HideInteractionUI Instance;
    public TextMeshProUGUI promptText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        gameObject.SetActive(false);
    }

    public void Show(string message)
    {
        gameObject.SetActive(true);
        if (promptText != null)
        {
            promptText.text = message;
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
