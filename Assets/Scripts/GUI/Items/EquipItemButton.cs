using UnityEngine;

public class EquipItemButton : MonoBehaviour
{
    public void CheckIfCanEquip(Item item)
    {
        if (item is not EquippableItem)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
    }
}
