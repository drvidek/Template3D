using UnityEngine;
using UnityEngine.Events;

public class InvokeAfterDelay : MonoBehaviour
{
    [Tooltip("Whether the timer is currently ticking. Set this to true to make the delay start immediately on Start.")]
    public bool isTicking;

    [Tooltip("The amount of time, in seconds, to wait before invoking the event.")]
    public float delay;

    [Tooltip("Whether the timer should automatically restart after ending.")]
    public bool looping;

    [Tooltip("Event invoked when the delay has completed.")]
    public UnityEvent onDelayComplete;

    // Internal variable to track the current delay time.
    private float delayCurrent;

    void Start()
    {
        // Set the current delay to the initial delay value.
        delayCurrent = delay;
    }

    void Update()
    {
        // If the timer is not currently ticking, do nothing.
        if (!isTicking)
        {
            return;
        }

        // Decrease the current delay by the time that has passed since the last frame.
        delayCurrent -= Time.deltaTime;

        // If the current delay has reached 0 or below...
        if (delayCurrent <= 0)
        {
            // Invoke the onDelayComplete event
            onDelayComplete.Invoke();

            // If looping is enabled, reset the current delay to the initial delay value to start the timer again.
            if (looping)
            {
                // We add the delay to the current delay instead of setting it to the delay,
                // to account for any extra time that has passed since the timer reached 0.
                delayCurrent += delay;
            }
            else
            {
                // If looping is not enabled, stop the timer.
                Stop();
            }
        }
    }

    /// <summary>
    /// Restart the timer, setting the current delay back to the initial delay value and starting the timer if it was not already ticking.
    /// </summary>
    public void Restart()
    {
        isTicking = true;
        delayCurrent = delay;
    }

    /// <summary>
    /// Restart the timer with a new delay time, setting the current delay to the given duration and starting the timer if it was not already ticking.
    /// </summary>
    /// <param name="duration"></param>
    public void Restart(float duration)
    {
        Restart();
        delayCurrent = duration;
    }

    /// <summary>
    /// Pause the timer, keeping the current delay time but stopping the timer from counting down until Resume or Restart is called.
    /// </summary>
    public void Pause()
    {
        isTicking = false;
    }

    /// <summary>
    /// Resume the timer if it is currently paused, allowing it to continue counting down from the current delay time. If the timer is not currently paused, this does nothing.
    /// </summary>
    public void Resume()
    {
        if (delayCurrent == 0)
        {
            return;
        }
        isTicking = true;
    }

    /// <summary>
    /// Stop the timer, resetting the current delay time to 0 and stopping the timer from counting down until Restart is called. This will not invoke the onDelayComplete event, even if the timer was active when Stop was called.
    /// </summary>
    public void Stop()
    {
        delayCurrent = 0;
        isTicking = false;
    }
}
