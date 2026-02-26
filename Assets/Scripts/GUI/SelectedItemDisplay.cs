using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelectedItemDisplay : MonoBehaviour
{
    public Image displayIcon;

    public TextMeshProUGUI nameLabel, descriptionLabel, detailsLabel;

    public void SetFromItem(Item item)
    {     
        displayIcon.sprite = item.itemIcon;
        nameLabel.text = item.name;
        descriptionLabel.text = item.description;
        detailsLabel.text = $"${item.sellValue} / {item.weight}kg";
    }
}
