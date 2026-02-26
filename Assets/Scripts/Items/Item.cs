using UnityEngine;
using UnityEngine.Events;

// A ScriptableObject is an asset which can hold data without being attached to a GameObject first.
// This allows us to define a category of data (in this case, items) and make as many instances of that data as we want.

/// <summary>
/// A ScriptableObject representing an item in the game. 
/// </summary>

// The CreateAssetMenu attribute adds the ability to create this ScriptableObject as an asset 
// Right-clicking in the project window and selecting Create > RunePets > New Item
[CreateAssetMenu(fileName = "New Item", menuName = "Scriptable Objects/New Item")]
public class Item : ScriptableObject
{
    [Tooltip("The name of the item")]
    public string itemName;

    [Tooltip("The icon for the item")]
    public Sprite itemIcon;

    [Tooltip("A description of the item")]
    public string description;

    [Tooltip("The weight of the item")]
    public float weight;

    [Tooltip("The value of the item when selling to a shop")]
    public float sellValue;
}
