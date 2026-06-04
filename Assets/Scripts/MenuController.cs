using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject healthBar;
    public TextMeshProUGUI currentHP;
    private PlayerController playerController;
    private HealthManager healthManager;
    private bool isMenuOpen = false;

    void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
        healthManager = FindFirstObjectByType<HealthManager>();
        isMenuOpen = false;
        menuCanvas.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            toggleMenu();
        }

        if (isMenuOpen && healthManager != null)
        {
            currentHP.text = healthManager.healthAmount + " / 100";
        }
    }

    public void toggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        menuCanvas.SetActive(isMenuOpen);
        healthBar.SetActive(!isMenuOpen);

        if (playerController != null)
        {
            playerController.isPaused = isMenuOpen;

            if (isMenuOpen)
            {
                playerController.StopMovement();
            }
        }

        Time.timeScale = isMenuOpen ? 0 : 1;
    }
}
