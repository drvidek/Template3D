using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class InventoryDisplay : MonoBehaviour
{
    public Item[] items;

    public Transform itemDisplayContainer;
    public InventoryDisplayItem itemDisplayPrefab;

    public UnityEvent<Item> onItemSelected;

    void Start()
    {
        Open();
    }

    public void Open()
    {
        foreach (Item item in items)
        {
            InventoryDisplayItem itemDisplay = Instantiate(itemDisplayPrefab, itemDisplayContainer);
            itemDisplay.DisplayItem(item);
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

    public void Close()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
