using UnityEngine;
using TMPro;

public class NoteUIController : MonoBehaviour
{
    public GameObject notePanel;
    public TextMeshProUGUI noteText;

    private PlayerController playerController;

    void Start()
    {
        notePanel.SetActive(false);
        playerController = FindFirstObjectByType<PlayerController>();
    }

    public void OpenNote(string content)
    {
        noteText.text = content;
        notePanel.SetActive(true);

        if (playerController != null)
        {
            playerController.isPaused = true;
            playerController.StopMovement();
        }
    }

    public void CloseNote()
    {
        if (playerController != null) playerController.isPaused = false;

        notePanel.SetActive(false);
    }
}
