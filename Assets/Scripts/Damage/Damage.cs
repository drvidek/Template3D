using System;

[Serializable]
public struct Damage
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

    public float amount;

    public Type type;

    public Source source;

    public Damage OverTime(float seconds)
    {
        Damage damage = this;
        damage.amount *= seconds;
        return damage;
    }

    public float WithWeakness(Type type)
    {
        float amount = this.amount;

        if (type == this.type)
        {
            amount *= 2f;
        }
        
        return amount;
    }
}
