using UnityEngine;
using UnityEngine.Events;

public class CodeTrigger : MonoBehaviour
{
    [Header("Code Settings")]
    public string currentCode = "1234";
    public int totalAttempts = 3;

    private InteractWith interactWith;

    private void Awake()
    {
        interactWith = GetComponent<InteractWith>();
    }

    public void initiateCode()
    {
        CodeLockManager.Instance.OpenLock(currentCode, totalAttempts, () =>
        {
            if (interactWith != null)
            {
                interactWith.Interact();
            }
        });
    }
}
