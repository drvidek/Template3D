using UnityEngine;
using UnityEngine.Events;

public class PlayerCharacterInput : CharacterInput
{
    public InputButton jump = new InputButton("Jump");
    public UnityEvent onJumpPress;
    public UnityEvent onJumpHold;

    void Update()
    {
        if (jump.WasPressed())
        {
            onJumpPress.Invoke();
        }

        if (jump.IsHeld())
        {
            onJumpHold.Invoke();
        }
    }

    protected override Vector3 GetRawDirection()
    {
        return new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
    }
}
