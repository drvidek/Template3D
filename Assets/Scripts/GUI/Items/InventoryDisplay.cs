using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class InventoryDisplay : MonoBehaviour
{
    public Inventory currentInventory;
    public Transform itemDisplayContainer;
    public InventoryDisplayItem itemDisplayPrefab;

    public UnityEvent<Item> onItemSelected;

    public void OpenFrom(Inventory inventory)
    {
        currentInventory = inventory;
        Open();
    }

    public void Open()
    {
        if (!currentInventory)
        {
            Debug.LogError("No inventory assigned to InventoryDisplay. Either set an inventory in the inspector or use OpenFrom(Inventory) to assign one when opening.");
            return;
        }

        if (itemDisplayContainer.childCount > 0)
        {
            Debug.LogWarning("InventoryDisplay is already open and populated with items. Close the display before opening again.");
            return;
        }

        foreach (Item item in currentInventory.GetItems())
        {
            InventoryDisplayItem itemDisplay = Instantiate(itemDisplayPrefab, itemDisplayContainer);
            itemDisplay.SetFromItem(item);
            itemDisplay.GetComponent<Button>().onClick.AddListener(delegate { SelectItem(item); });
        }
    }

    public void SelectItem(Item item)
    {
        if (!item)
        {
            return;
        }
        onItemSelected.Invoke(item);
    }

    public void RemoveFromDisplay(Item item)
    {
        foreach (Transform child in itemDisplayContainer)
        {
            InventoryDisplayItem displayItem = child.GetComponent<InventoryDisplayItem>();
            if (displayItem && displayItem.item == item)
            {
                Destroy(child.gameObject);
                return;
            }
        }
    }

    public void Close()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
