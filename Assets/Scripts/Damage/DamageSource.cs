using UnityEngine;

public class DamageSource : MonoBehaviour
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

    public Type type;

    public Source source;

    public float amount;
}
