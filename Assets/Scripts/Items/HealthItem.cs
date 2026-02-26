using UnityEngine;

[CreateAssetMenu(fileName = "NewHealthItem", menuName = "Scriptable Objects/New Health Item")]
public class HealthItem : Item
{
    public float healAmount;

    public void Use(DamageReceiver target)
    {
        target.Heal(healAmount);
    }
}
