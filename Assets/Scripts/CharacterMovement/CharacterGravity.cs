using UnityEngine;

public class CharacterGravity : MonoBehaviour
{
    public float gravity = 9.8f;

    private CharacterMover characterMover;
    private PlayerCharacterInput characterInput;

    private Vector3 motion = new();

    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
        characterInput = GetComponent<PlayerCharacterInput>();
    }

    void Update()
    {
        if (characterInput.GetJumpPressed() && characterMover.wasGrounded)
        {
            return;
        }

        // Get the current motion
        motion = characterMover.movementThisFrame;

        // Replace the vertical movement with motion from last frame,
        // adjusted by gravity
        motion.y = characterMover.movementLastFrame.y - gravity * Time.deltaTime;

        // If the character was grounded...
        if (characterMover.wasGrounded)
        {
            // Just use a very slight downward pull
            motion.y = -1f;
        }

        // Override motion from the mover
        characterMover.OverrideMotion(motion);
    }
}
