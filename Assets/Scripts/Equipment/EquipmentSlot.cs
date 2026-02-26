using System;
using UnityEngine;
using UnityEngine.Events;

public class EquipmentSlot : MonoBehaviour
{
    [Flags]
    public enum Position
    {
        Head = 0,
        LeftHand = 1,
        RightHand = 2,
        EitherHand = LeftHand | RightHand,
        Body = 4,
        Legs = 8,
    }

    public EquippableItem equippedItem;

    public UnityEvent<EquippableItem> onItemEquipped;

    public UnityEvent onItemUnequipped;

    public void EquipItem(EquippableItem item)
    {
        equippedItem = item;
        onItemEquipped.Invoke(item);
    } 

    public void UnequipItem()
    {
        equippedItem = null;
        onItemUnequipped.Invoke();
    }
}
