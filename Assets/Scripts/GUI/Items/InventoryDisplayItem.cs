using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplayItem : MonoBehaviour
{
    public Item item;
    public Image image;

    public void SetFromItem(Item item)
    {
        if (!item)
        {
            return;
        }
        this.item = item;
        image.sprite = item.itemIcon;
    }
}
