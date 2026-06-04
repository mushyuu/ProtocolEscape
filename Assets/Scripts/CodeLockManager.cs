using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.UIElements;

public class CodeLockManager : MonoBehaviour
{
    public static CodeLockManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI codeDisplayField;
    [SerializeField] private Image panelDisplay;
    [SerializeField] private GameObject UIPanel;

    private string correctCode;
    private int maxAttempts;
    private string currentInput = "";
    private int currentAttempt = 0;

    private UnityAction onWin;
    private PlayerController playerController;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;

        playerController = FindFirstObjectByType<PlayerController>();
    }

    public void OpenLock(string code, int attempts, UnityAction onSuccess)
    { 
        correctCode = code;
        maxAttempts = attempts;
        onWin = onSuccess;

        currentAttempt = 0;
        ClearInput();

        UIPanel.SetActive(true);

        if (playerController != null)
        {
            playerController.isPaused = true;
            playerController.StopMovement();
        }
    }

    private void OnEnable()
    {
        ClearInput();
    }

    public void PressDigit(int number)
    { 
        if (currentInput.Length < 7 && currentInput.Length < correctCode.Length)
        {
            currentInput += number.ToString();
            UpdateDisplay();
        }
    }

    public void SubmitCode()
    {
        if (currentInput.Length > 0) CheckCode();
    }

    private void CheckCode()
    { 
        if (currentInput == correctCode)
        {
            onWin?.Invoke();
            CloseUI();
        }
        else
        {
            currentAttempt++;

            if (currentAttempt >= maxAttempts) CloseUI();
            else ClearInput();
        }
    }

    public void CloseUI()
    { 
        UIPanel.SetActive(false);
        currentInput = "";

        if (playerController != null) playerController.isPaused = false;
    }

    private void UpdateDisplay()
    {
        codeDisplayField.text = currentInput;
    }

    public void ClearInput()
    { 
        currentInput = "";
        UpdateDisplay();
    }
}
