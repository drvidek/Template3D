using UnityEngine;
using UnityEngine.Events;

public class DamageReceiver : MonoBehaviour
{
    public Damage.Source immunity;

    public Damage.Type weakness;

    public UnityEvent<float> onDamageReceived;

    public void TakeDamage(Damage damage)
    {
        if (damage.source == immunity)
        {
            return;
        }

        onDamageReceived.Invoke(-damage.WithWeakness(weakness));
    }
}
