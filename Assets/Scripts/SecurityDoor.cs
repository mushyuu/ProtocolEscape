using UnityEngine;

public class SecurityDoor : MonoBehaviour
{
    public int RequiredKeycardID;
    private bool isOpen = false;

    public SpriteRenderer doorSpriteRenderer;
    public Sprite closedSprite;
    public Sprite openedSprite;

    public string messageWhileUnopened;

    public Collider2D doorCollider;

    private void Start()
    {
        if (doorSpriteRenderer != null && closedSprite != null)
        {
            doorSpriteRenderer.sprite = closedSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isOpen)
        {
            if (InventoryController.Instance.HasItem(RequiredKeycardID))
            {
                OpenDoor();
            }
            else
            {
                HideInteractionUI.Instance.Show(messageWhileUnopened);
                Invoke("ClearNotification", 1.5f);
            }
        }
    }

    private void OpenDoor()
    {
        isOpen = true;

        Debug.Log("Door opened!");

        if (doorSpriteRenderer != null && openedSprite != null)
        {
            doorSpriteRenderer.sprite = openedSprite;
        }

        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }
    }

    private void ClearNotification()
    {
        HideInteractionUI.Instance.Hide();
    }
}
