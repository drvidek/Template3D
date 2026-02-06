using UnityEngine;

public class CharacterJump : MonoBehaviour
{
    // Jumping power of the character.
    public float jumpPower = 10f;

    // Gravity force applied to the character.
    public float gravity = 9.81f;

    // Track the character's vertical velocity.
    private float yVelocity = 0f;

    // Reference to the CharacterController component.
    private CharacterController characterController;

    void Start()
    {
        // Get the CharacterController component attached to the same GameObject.
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Move the character vertically using the CharacterController's Move method.
        // This will force an update to the character's grounded state, which is important for our jump logic.
        characterController.Move(Vector3.up * yVelocity * Time.deltaTime);
        
        // Apply gravity to the current y velocity.
        yVelocity -= gravity * Time.deltaTime;

        // If the Jump button (spacebar) is pressed AND the character is grounded...
        if (Input.GetButtonDown("Jump") && characterController.isGrounded)
        {
            // Apply jump power to the vertical movement, to start our jump next frame
            yVelocity = jumpPower;
        }
    }
}
