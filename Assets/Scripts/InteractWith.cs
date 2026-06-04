using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InteractWith : MonoBehaviour
{
    [Header("General Settings")]
    public Sprite beforeCheckingSprite;
    public Sprite afterCheckingSprite;

    public string messageIfChecked = "Empty";
    public string initialMessage = "Empty";
    public bool hasShownInitialMessage = false;

    [Header("Search Settings")]
    public bool isSearchable; // can we search this?
    public float searchTime = 5f; // how long does it take to search?

    [Header("Loot Settings (GameObjects)")]
    public bool containsLoot;
    public GameObject[] lootPrefabs; // array of items
    public Transform dropPoint; // items popping out

    private SpriteRenderer sr;
    public GameObject searchUI;
    public Image searchProgressBar;

    private PlayerController playerController;
    private bool hasBeenChecked = false;
    private bool isSearching = false;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        searchUI.SetActive(false);

        if (beforeCheckingSprite != null)
        {
            sr.sprite = beforeCheckingSprite;
        }

        if (dropPoint == null) dropPoint = transform;
    }

    public void Interact()
    {
        if (hasBeenChecked || isSearching)
        {
            if (hasBeenChecked)
            {
                HideInteractionUI.Instance.Show(messageIfChecked);
                Invoke("ClearNotification", 2f);
            }

            return;
        }

        if (!hasShownInitialMessage)
        {
            HideInteractionUI.Instance.Show(initialMessage);
            hasShownInitialMessage = true;

            Invoke("ClearNotification", 2f);
            return;
        }

        if (isSearchable) StartSearching();
        else FinishInteraction();
    }

    private void ToggleItemDrops()
    {
        if (containsLoot && lootPrefabs.Length > 0)
        {
            HideInteractionUI.Instance.Show("Found something!");
            DropLoot();
        }
        else if (isSearchable)
        {
            HideInteractionUI.Instance.Show("Nothing found.");
        }
    }

    private void DropLoot()
    {
        // goes through each item in the list
        foreach (GameObject item in lootPrefabs)
        {
            if (item != null)
            {
                Vector3 randomOffset = new Vector3(
                    Random.Range(-0.5f, 0.5f),
                    Random.Range(-0.5f, 0.5f),
                    0f
                );

                Vector3 spawnPosition = dropPoint.position + randomOffset;
                Instantiate(item, spawnPosition, Quaternion.identity);
            }
        }
    }

    public void StartSearching()
    { 
        if (playerController == null) playerController = FindFirstObjectByType<PlayerController>();
        if (!isSearching) StartCoroutine(PerformSearch());
    }

    private IEnumerator PerformSearch()
    {
        isSearching = true;

        if (playerController != null)
        {
            playerController.isPaused = true;
            playerController.StopMovement();
        }

        if (searchUI != null) searchUI.SetActive(true);
        if (searchProgressBar != null) searchProgressBar.fillAmount = 0f;

        float timer = 0f;

        // runs until search is done
        while (timer < searchTime)
        {
            timer += Time.unscaledDeltaTime;

            if (searchProgressBar != null)
            {
                searchProgressBar.fillAmount = timer / searchTime;
            }

            yield return null;
        }

        // once search is done
        if (searchUI != null) searchUI.SetActive(false); //get rid of ui
        if (playerController != null) playerController.isPaused = false;
        isSearching = false;

        FinishInteraction();

        Debug.Log("Search finished!");
    }

    private void FinishInteraction()
    {
        hasBeenChecked = true;

        if (afterCheckingSprite != null)
        {
            sr.sprite = afterCheckingSprite;
        }

        ToggleItemDrops();
        Invoke("ClearNotification", 1f);
    }

    private void ClearNotification()
    {
        HideInteractionUI.Instance.Hide();
    }

    public bool CheckedStatus()
    {
        return hasBeenChecked;
    }
}
