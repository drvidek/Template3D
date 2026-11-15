using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDetailsDisplay : MonoBehaviour
{
    public Image displayIcon;

    public TextMeshProUGUI nameLabel, descriptionLabel, detailsLabel;

    void OnEnable()
    {
        Clear();
    }

    public void Clear()
    {
        // We make the colour clear because a null sprite renders a white square
        displayIcon.color = Color.clear;
        nameLabel.text = "";
        descriptionLabel.text = "";
        detailsLabel.text = "";
    }

    public void DisplayDetails(Item item)
    {
        if (!item)
        {
            Clear();
            return;
        }
        displayIcon.color = Color.white;
        displayIcon.sprite = item.itemIcon;
        nameLabel.text = item.name;
        descriptionLabel.text = item.description;
        detailsLabel.text = $"${item.sellValue} / {item.weight}kg";
    }

}
