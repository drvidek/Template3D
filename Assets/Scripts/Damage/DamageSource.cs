using UnityEngine;

public class DamageSource : MonoBehaviour
{
    public enum Applied
    {
        Instantly,
        PerSecond
    }

    public Damage damage;

    public Applied applied;

    private void TryApplyDamage(GameObject gameObject, Applied context)
    {
        if (context != applied)
        {
            return;
        }

        if (gameObject.GetComponent<DamageReceiver>())
        {
            Damage finalDamage = damage;

            if (applied == Applied.PerSecond)
            {
                finalDamage = damage.MakePerSecond(Time.fixedDeltaTime);
            }

            gameObject.GetComponent<DamageReceiver>().TakeDamage(finalDamage);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        TryApplyDamage(collision.gameObject, Applied.Instantly);
    }

    void OnCollisionStay(Collision collision)
    {
        TryApplyDamage(collision.gameObject, Applied.PerSecond);
    }

    void OnTriggerEnter(Collider other)
    {
        TryApplyDamage(other.gameObject, Applied.Instantly);
    }

    void OnTriggerStay(Collider other)
    {
        TryApplyDamage(other.gameObject, Applied.PerSecond);
    }

    void OnParticleCollision(GameObject other)
    {
        TryApplyDamage(other.gameObject, Applied.Instantly);
    }
}
