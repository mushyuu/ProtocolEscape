using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary; // reference to the item dictionary

    public GameObject inventoryPanel; // the panel that contains the inventory UI
    public GameObject slotPrefab; // prefab for the inventory slots
    public int numSlots = 10; 
    public GameObject[] itemPrefabs;

    public static InventoryController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        { 
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        itemDictionary = FindFirstObjectByType<ItemDictionary>();

        for (int i = 0; i < numSlots; i++)
        {
            SlotScript slot = Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<SlotScript>();
            if (i < itemPrefabs.Length)
            {
                GameObject item = Instantiate(itemPrefabs[i], slot.transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // center the item in the slot
                slot.currentItem = item;
            }
        }
    }

    public bool AddItem(GameObject itemPrefab)
    {
        ItemScript itemToAdd = itemPrefab.GetComponent<ItemScript>();
        if (itemToAdd == null) return false;
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            SlotScript slot = slotTransform.GetComponent<SlotScript>();
            if (slot != null && slot.currentItem != null)
            {
                ItemScript slotItem = slot.currentItem.GetComponent<ItemScript>();
                if (slotItem != null && slotItem.ID == itemToAdd.ID && slotItem.isStackable())
                {
                    slotItem.AddToStack();
                    return true; // item added successfully
                }
            }
        }

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            SlotScript slot = slotTransform.GetComponent<SlotScript>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // center the item in the slot
                slot.currentItem = newItem;
                return true; // item added successfully
            }
        }
        Debug.Log("Inventory is full!");
        return false; // inventory is full
    }

    public bool HasItem(int itemID)
    { 
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            SlotScript slot = slotTransform.GetComponent<SlotScript>();
            if (slot != null && slot.currentItem != null)
            {
                ItemScript slotItem = slot.currentItem.GetComponent<ItemScript>();
                if (slotItem != null && slotItem.ID == itemID)
                {
                    return true; // item found in inventory
                }
            }
        }
        return false; // item not found in inventory
    }
}
