using UnityEngine;

public class CharacterMover : MonoBehaviour
{
    private CharacterController characterController;

    private Vector3 movementThisFrame = new();

    private Vector3 movementLastFrame = new();

    /// <summary>
    /// Whether the character is grounded or not. This is updated at the end of each frame, so it will be accurate for the next frame's movement calculations.
    /// </summary>
    [HideInInspector]
    public bool wasGrounded;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        characterController.Move(movementThisFrame * Time.deltaTime);
        wasGrounded = characterController.isGrounded;
        movementLastFrame = movementThisFrame;
        movementThisFrame = new();
    }
    
    /// <summary>
    /// Add motion to the Character Mover for this frame. Delta time is accounted for later, do not use it here.
    /// </summary>
    /// <param name="motion"></param>
    public void AddMotion(Vector3 motion)
    {
        movementThisFrame += motion;
    }

    public void OverrideMotion(Vector3 newMotion)
    {
        movementThisFrame = newMotion;
    }

    /// <summary>
    /// Get the current motion this frame for this character.
    /// </summary>
    /// <returns></returns>
    public Vector3 GetCurrentMotion()
    {
        return movementThisFrame;
    }

    /// <summary>
    /// Get the last frame of movement for this character.
    /// </summary>
    /// <returns></returns>
    public Vector3 GetLastMovement()
    {
        return movementLastFrame;
    }
}
