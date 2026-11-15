using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplayItem : MonoBehaviour
{
    public Item item;
    public Image image;

    public InventoryDisplay inventoryDisplay;

    public void Initialize(InventoryDisplay inventoryDisplay, Item item)
    {
        this.inventoryDisplay = inventoryDisplay;
        GetComponent<Button>().onClick.AddListener(SelectItem);
        SetFromItem(item);
    }

    public void SetFromItem(Item item)
    {
        if (!item)
        {
            return;
        }
        this.item = item;
        image.sprite = item.itemIcon;
    }

    public void SelectItem()
    {
        inventoryDisplay.SelectItem(this);
    }
}
