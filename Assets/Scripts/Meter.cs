using UnityEngine;
using UnityEngine.Events;

public class Meter : MonoBehaviour
{
    [Tooltip("The maximum value of the meter.")]
    public float valueMaximum;

    [Tooltip("The current value of the meter.")]
    public float valueCurrent;

    [Tooltip("Event invoked when the meter becomes full.")]
    public UnityEvent onFull;

    [Tooltip("Event invoked when the meter becomes empty.")]
    public UnityEvent onEmpty;

    [Tooltip("Event invoked when the meter changes, passing the 0..1 percentage of how full the meter is.")]
    public UnityEvent<float> onChange;

    /// <summary>
    /// Adjust the current value of the meter by the given amount. The value will be clamped between 0 and the maximum value. 
    /// </summary>
    /// <param name="amount"></param>
    public void Adjust(float amount)
    {
        // Adjust the current value by the given amount, and clamp it between 0 and the maximum value.
        valueCurrent = Mathf.Clamp(valueCurrent + amount, 0, valueMaximum);

        onChange.Invoke(GetPercent());

        // If the current value is now 0...
        if (valueCurrent == 0)
        {
            // Invoke the onEmpty event
            onEmpty.Invoke();
        }

        // If the current value is now equal to the maximum value...
        if (valueCurrent == valueMaximum)
        {
            // Invoke the onFull event
            onFull.Invoke();
        }
    }

    /// <summary>
    /// Instantly empty the meter to a value of 0, and invoke the onEmpty event. 
    /// </summary>
    public void Empty()
    {
        valueCurrent = 0;
        onEmpty.Invoke();
    }

    /// <summary>
    /// Instantly fill the meter to its maximum value, and invoke the onFull event.
    /// </summary>
    public void Fill()
    {
        valueCurrent = valueMaximum;
        onFull.Invoke();
    }

    /// <summary>
    /// Set the current value of the meter to the given value, clamped between 0 and the maximum value. This will not invoke any events, so use this for instant changes without triggering onEmpty or onFull.
    /// </summary>
    /// <param name="value"></param>
    public void Set(float value)
    {
        valueCurrent = Mathf.Clamp(value, 0, valueMaximum);
        onChange.Invoke(GetPercent());
    }

    /// <summary>
    /// Get the current value of the meter as a percentage of the maximum value, between 0 and 1. `
    /// </summary>
    /// <returns></returns>
    public float GetPercent()
    {
        return valueCurrent / valueMaximum;
    }
}
