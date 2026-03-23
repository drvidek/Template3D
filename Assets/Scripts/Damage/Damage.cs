using UnityEngine;

public class Damage : MonoBehaviour
{
    public enum Type
    {
        Melee,
        Ranged,
        Magic
    }

    public enum Source
    {
        Neutral,
        Player,
        Enemy,
    }

    public enum Applied
    {
        Instantly,
        PerSecond
    }

    public Type type;

    public Source source;

    public Applied applied;

    public float amount;

    public void Apply(DamageReceiver receiver)
    {
        float amountFinal = amount;

        if (applied == Applied.PerSecond)
        {
            amountFinal *= Time.deltaTime;
        }

        receiver.TakeDamage(amountFinal, source);
    }

    private void TryApplyDamage(GameObject gameObject, Applied context)
    {
        if (context != applied)
        {
            return;
        }

        if (gameObject.GetComponent<DamageReceiver>())
        {
            Apply(gameObject.GetComponent<DamageReceiver>());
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
