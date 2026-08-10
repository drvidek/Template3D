using UnityEngine;

public class CharacterMover : MonoBehaviour
{
    private CharacterController characterController;

    public Vector3 movementThisFrame = new();

    public Vector3 movementLastFrame = new();

    public float verticalMotion;

    /// <summary>
    /// Whether the character is grounded or not. This is set at the end of each frame, so it will be accurate for the next frame's movement calculations.
    /// </summary>
    public bool wasGrounded;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        movementThisFrame.y = verticalMotion;
        characterController.Move(movementThisFrame * Time.deltaTime);
        wasGrounded = characterController.isGrounded;
        movementLastFrame = movementThisFrame;
        movementThisFrame = new();
    }

    /// <summary>
    /// Add motion to the Character Mover for this frame. Delta time is accounted for later, do not use it here.
    /// </summary>
    /// <param name="motion"></param>
    public void AddHorizontalMotion(Vector3 motion)
    {
        motion.y = 0;
        movementThisFrame += motion;
    }

    public void SetHorizontalMotion(Vector3 motion)
    {
        movementThisFrame = motion;
    }

    public void AddVerticalMotion(float amount)
    {
        verticalMotion += amount;
    }

    public void SetVerticalMotion(float amount)
    {
        verticalMotion = amount;
    }
}