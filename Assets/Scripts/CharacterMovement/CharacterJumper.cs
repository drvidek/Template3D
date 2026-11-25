using UnityEngine;

public class CharacterJumper : CharacterMovementBehaviour
{
    public float jumpPower = 10f;

    public void TryToJump()
    {
        if (characterMover.wasGrounded)
        {
            characterMover.SetVerticalMotion(jumpPower);
        }
    }
}
