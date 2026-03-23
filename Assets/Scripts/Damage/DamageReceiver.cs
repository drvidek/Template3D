using UnityEngine;

public class DamageReceiver : MonoBehaviour
{
    [SerializeField] private Meter health;

    [SerializeField] private bool isHealable;

    [SerializeField] private Damage.Source immunity;

    public void TakeDamage(float damage, Damage.Source source)
    {
        if (source == immunity)
        {
            return;
        }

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
