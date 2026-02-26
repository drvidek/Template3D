using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> items = new List<Item>();
    public UnityEvent<Item> onItemAdded;
    public UnityEvent<Item> onItemRemoved;

    public List<Item> GetItems()
    {
        return items;
    }

    public void AddItem(Item item)
    {
        items.Add(item);
    }

    public void RemoveItem(Item item)
    {
        items.Remove(item);
    }

    public bool Has(Item item)
    {
        return items.Contains(item);
    }

    public int GetCount()
    {
        return items.Count;
    }

    public float GetTotalWeight()
    {
        float totalWeight = 0f;
        foreach (Item item in items)
        {
            totalWeight += item.weight;
        }
        return totalWeight;
    }
}
