using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryDisplay : MonoBehaviour
{
    public Item[] items;

    public Transform itemDisplayContainer;
    public ItemDisplay itemDisplayPrefab;

    public Image displayIcon;

    public TextMeshProUGUI nameLabel, descriptionLabel, detailsLabel;

    void Start()
    {
        Open();
    }

    public void Open()
    {
        foreach (Item item in items)
        {
            ItemDisplay itemDisplay = Instantiate(itemDisplayPrefab, itemDisplayContainer);
            itemDisplay.DisplayItem(item);
            itemDisplay.GetComponent<Button>().onClick.AddListener(delegate { DisplayItem(item); });
        }
    }

    public void DisplayItem(Item item)
    {
        if (!item)
        {
            return;
        }
        displayIcon.sprite = item.itemIcon;
        nameLabel.text = item.name;
        descriptionLabel.text = item.description;
        detailsLabel.text = $"${item.sellValue} / {item.weight}kg";
    }

    public void Close()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
