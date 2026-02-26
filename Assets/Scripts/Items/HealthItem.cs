using UnityEngine;

[CreateAssetMenu(fileName = "HealthItem", menuName = "Scriptable Objects/HealthItem")]
public class HealthItem : ScriptableObject
{
    public float healAmount;

    public void Use(DamageReceiver target)
    {
        //target.Heal(healAmount);
    }
}
