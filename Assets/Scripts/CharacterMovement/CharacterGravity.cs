using UnityEngine;

public class CharacterGravity : CharacterMovementBehaviour
{
    public float gravity = 9.8f;

    void Update()
    {
        if (characterMover.wasGrounded)
        {
            return;
        }

        // If the character was grounded...
        if (characterMover.wasGrounded && characterMover.verticalMotion < 0)
        {
            // Just use a very slight downward pull
            characterMover.SetVerticalMotion(-1f);
        }

        // Add gravity to the vertical motion
        characterMover.AddVerticalMotion(-gravity * Time.deltaTime);
    }
}
