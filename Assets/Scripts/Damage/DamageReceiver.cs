using UnityEngine;
using UnityEngine.Events;

public class DamageReceiver : MonoBehaviour
{
    public Damage.Source immunity;

    public Damage.Type weakness;

    public UnityEvent<float> onDamageReceived;

    // This is further Abstraction.
    // The user doesn't need to know how to calculate whether damage will apply,
    // nor what values to use to determine the amount.
    // We provide them a simple interface which just asks for a damage struct.
    public void TakeDamage(Damage damage)
    {
        if (!damage.WillAffect(immunity))
            return;

        onDamageReceived.Invoke( damage.MotionValue(weakness) );
    }
}
