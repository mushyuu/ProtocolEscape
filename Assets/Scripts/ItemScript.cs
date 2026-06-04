using TMPro;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemScript : MonoBehaviour
{
    public int ID;
    public enum ItemType { Consumable, Unique }
    public string ItemName;
    public ItemType itemType;
    public int quantity = 1;

    public int healAmount = 0;

    private TMP_Text quantityText;

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        updateQuantityDisplay();
    }

    public void ConsumeItem()
    {
        UseItem();

        if (itemType == ItemType.Consumable)
        {
            HealthManager healthManager = FindFirstObjectByType<HealthManager>();

            if (healthManager != null)
            {
                healthManager.Heal(healAmount);

                RemoveFromStack(1);
                if (quantity <= 0) Destroy(gameObject);
            }
        }
    }

    public virtual void UseItem()
    {
        Debug.Log($"Using item: {ItemName}");
    }

    public void updateQuantityDisplay()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
        }
    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount;
        updateQuantityDisplay();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removedAmount = Mathf.Min(amount, quantity);
        quantity -= removedAmount;
        updateQuantityDisplay();
        return removedAmount;
    }

    public GameObject CloneItem(int newQuantity)
    { 
        GameObject clone = Instantiate(gameObject);
        ItemScript cloneItem = clone.GetComponent<ItemScript>();
        cloneItem.quantity = newQuantity;
        cloneItem.updateQuantityDisplay();
        return clone;
    }

    public virtual void PickUp()
    {
        Sprite ItemIcon = GetComponent<SpriteRenderer>()?.sprite;
        if (ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPickup(ItemName, ItemIcon);
        }
    }

    public bool isStackable()
    {
        switch (itemType)
        {
            default:
                case ItemType.Consumable:
                    return true;
                case ItemType.Unique:
                    return false;
        }
    }
}
