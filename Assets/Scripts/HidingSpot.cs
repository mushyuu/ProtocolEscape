using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    [Header("Closet Visuals")]
    public Sprite openSprite;
    public Sprite closedSprite;
    public SpriteRenderer closetRenderer;

    private bool playerInRange = false;
    private bool isCurrentlyHiding = false;
    private PlayerController playerController;

    public GameObject uiPrompt;

    private void Awake()
    {
        closetRenderer.sprite = openSprite;
    }

    private void Update()
    {
        if (playerInRange && !isCurrentlyHiding)
        {
            HideInteractionUI.Instance.Show("Press E to Hide!");
        }

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleHiding();
        }
    }

    private void ToggleHiding()
    {
        SoundEffectManager.Play("Hiding");
        isCurrentlyHiding = !isCurrentlyHiding;
        closetRenderer.sprite = isCurrentlyHiding ? closedSprite : openSprite;
        playerController.SetHiddenState(isCurrentlyHiding);
        if (isCurrentlyHiding) HideInteractionUI.Instance.Hide();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            playerController = collision.GetComponent<PlayerController>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            HideInteractionUI.Instance.Hide();
            if (!isCurrentlyHiding) playerController = null;
        }
    }
}
