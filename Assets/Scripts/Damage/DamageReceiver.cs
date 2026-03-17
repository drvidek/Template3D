using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    [SerializeField] private Meter health;

    [SerializeField] private bool isHealable;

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
