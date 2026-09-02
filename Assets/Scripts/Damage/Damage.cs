using System;
using UnityEngine;

[Serializable]
public struct Damage
{
    public Damage(float amount, Type type, Source source = Source.Neutral)
    {
        this.amount = amount;
        this.type = type;
        this.source = source;
    }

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

    [SerializeField] private float amount;

    [SerializeField] private Type type;

    [SerializeField] private Source source;

    /// <summary>
    /// The amount of health which should be lost corresponding to the amount of damage. Always negative.
    /// </summary>
    /// <returns></returns>
    public float MotionValue()
    {
        // This is Abstraction. We hide the complex details from the user and provide a simple interface instead.
        return -Mathf.Abs(amount);
    }

    /// <summary>
    /// The amount of health which should be lost corresponding to the amount of damage. Increased if the given type weakness matches the damage type. Always negative.
    /// </summary>
    /// <param name="receivingWeakness"></param>
    /// <returns></returns>
    public float MotionValue(Type receivingWeakness)
    {
        // This is also abstraction. The user doesn't need to know what maths goes into calculating weaknesses.
        float mv = MotionValue();
        if (receivingWeakness == type)
        {
            mv *= 2f;
        }
        return mv;
    }

    public Damage MakePerSecond(float seconds)
    {
        // This is Encapsulation. The user cannot directly change 'amount'.
        // Instead, we provide a context-specific, controlled way to modify it.
        return new Damage(amount * seconds, type, source);
    }

    public bool WillAffect(Source receivingSource)
    {
        return source != receivingSource;
    }
}
