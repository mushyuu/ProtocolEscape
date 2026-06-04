using UnityEngine;
using UnityEngine.UI;

public class InventoryContextMenu : MonoBehaviour
{
    public static InventoryContextMenu Instance { get; private set; }

    public Button consumeButton;
    public Button splitButton;
    public Button backButton;

    private ItemScript targetItem;
    private ItemDragHandler targetDragHandler;

    private void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    public void Show(ItemScript item, ItemDragHandler dragHandler, Vector3 position)
    {
        targetItem = item;
        targetDragHandler = dragHandler;

        transform.position = position;
        gameObject.SetActive(true);

        consumeButton.gameObject.SetActive(item.itemType == ItemScript.ItemType.Consumable);

        splitButton.gameObject.SetActive(item.quantity > 1);

        consumeButton.onClick.RemoveAllListeners();
        consumeButton.onClick.AddListener(OnConsumeClicked);

        splitButton.onClick.RemoveAllListeners();
        splitButton.onClick.AddListener(OnSplitClicked);

        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(Close);
    }

    private void OnConsumeClicked()
    {
        targetItem.ConsumeItem();
        Close();
    }

    private void OnSplitClicked()
    {
        targetDragHandler.SplitStack();
        Close();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
