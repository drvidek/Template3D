using UnityEngine;
using UnityEngine.Events;

// This script manages the overall display of our inventory.
// It handles selecting and discarding items

public class InventoryDisplay : MonoBehaviour
{
    // The inventory currently being displayed
    public Inventory currentInventory;
    // The container that will hold icons for each of our inventory items
    public Transform displayItemContainer;
    // The prefab used to create inventory item icons
    public InventoryDisplayItem displayItemPrefab;
    // Event triggered when an item is selected
    public UnityEvent<Item> onItemSelected;

    // The inventory item currently being previewed
    private InventoryDisplayItem itemSelected;
    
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

        if (displayItemContainer.childCount > 0)
        {
            Debug.LogWarning("InventoryDisplay is already open and populated with items. Close the display before opening again.");
            return;
        }

        foreach (Item item in currentInventory.GetItems())
        {
            // Create a new display item for each item in the inventory,
            // and place it inside our display container
            InventoryDisplayItem itemDisplay = Instantiate(displayItemPrefab, displayItemContainer);
            itemDisplay.Initialize(this, item);
        }
    }

    public void SelectItem(InventoryDisplayItem itemDisplay)
    {
        itemSelected = itemDisplay;
        onItemSelected.Invoke(itemSelected.item);
    }

    // Discards the currently selected item from the inventory
    public void DiscardSelectedItem()
    {
        // If no item is selected, do nothing
        if (!itemSelected)
        {
            return;
        }
        // Remove the item from the inventory and destroy its display icon
        currentInventory.RemoveItem(itemSelected.item);
        Destroy(itemSelected.gameObject);
        itemSelected = null;

        // Notify listeners that no item is currently selected
        onItemSelected.Invoke(null);
    }

    public void Close()
    {
        // Remove all display items from the container
        foreach (Transform child in displayItemContainer)
        {
            Destroy(child.gameObject);
        }
        itemSelected = null;
    }
}
