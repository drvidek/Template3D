using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    public Meter health;

    public bool isHealable;

    public void TakeDamage(float damage)
    {
        health.Adjust(-damage);
    }

    public void Heal(float healAmount)
    {
        if (!isHealable)
        {
            return;
        }
        health.Adjust(healAmount);
    }
}
