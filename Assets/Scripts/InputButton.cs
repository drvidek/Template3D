using UnityEngine;

public class InputButton
{
    public InputButton(string action)
    {
        this.action = action;
    }

    private string action;

    /// <summary>
    /// Check if the input was pressed this frame.
    /// </summary>
    /// <returns></returns>
    public bool WasPressed()
    {
        return Input.GetButtonDown(action);
    }

    /// <summary>
    /// Check if the input is currently held.
    /// </summary>
    /// <returns></returns>
    public bool IsHeld()
    {
        return Input.GetButton(action);
    }

    /// <summary>
    /// Check if the input was released this frame.
    /// </summary>
    /// <returns></returns>.
    public bool WasReleased()
    {
        return Input.GetButtonUp(action);
    }
}
