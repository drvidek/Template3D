using UnityEngine;
using UnityEngine.UI;

public class ItemDisplay : MonoBehaviour
{
    public Image image;

    public void DisplayItem(Item item)
    {
        if (!item)
        {
            return;
        }
        image.sprite = item.itemIcon;
    }
}
