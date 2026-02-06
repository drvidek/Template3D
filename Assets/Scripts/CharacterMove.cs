using UnityEngine;

// The RequireComponent attribute ensures the components are added to the GameObject if they are not already added.
// typeof() is used to specify the type of component that is required.
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CameraSelector))]
public class CharacterMove : MonoBehaviour
{
    #region Public Variables
    // The Tooltip attribute provides a description of the variable in the Unity Inspector.
    [Tooltip("Walking speed of the character.")]
    public float speedWalk = 4f;

    [Tooltip("Running speed of the character.")]
    public float speedRun = 8f;
    #endregion

    #region Private Variables
    // CharacterController allows for easy movement of characters in a 3D environment, handling collisions and physics interactions.
    private CharacterController characterController;

    // Hold a referrence to our CameraSelector component
    private CameraSelector cameraSelector;

    // A Vector2 to store the horizontal and vertical input values for this frame.
    private Vector2 inputsThisFrame = new Vector2();

    // A Vector3 to store the movement for this frame, which will be calculated based on input and applied to the character.
    private Vector3 movement = Vector3.zero;
    #endregion

    void Start()
    {
        // Get the CharacterController component attached to the same GameObject.
        characterController = GetComponent<CharacterController>();

        // Get the CameraSelector component attached to the same GameObject.
        cameraSelector = GetComponent<CameraSelector>();
    }

    void Update()
    {
        // Get input from the horizontal and vertical axes (WASD or arrow keys).
        inputsThisFrame.x = Input.GetAxis("Horizontal");
        inputsThisFrame.y = Input.GetAxis("Vertical");

        // Create a movement vector based on the input.
        movement = new Vector3(inputsThisFrame.x, 0, inputsThisFrame.y);

        // Transform movement to be relative to the camera.
        movement = TransformMovement(movement); 

        // Check if the Left Shift key is held down for running.
        if (Input.GetKey(KeyCode.LeftShift))
        {
            // Apply running speed.
            movement *= speedRun;
        }
        else
        {
            // Apply walking speed.
            movement *= speedWalk;
        }

        // Move the character using the CharacterController's Move method.
        characterController.Move(movement * Time.deltaTime);
    }

    /// <summary>
    /// Transform a movement vector based on where the camera is looking.
    /// </summary>
    /// <param name="movement"></param>
    /// <returns></returns>
    private Vector3 TransformMovement(Vector3 movement)
    {
        // From our camera selector script, get the current camera transform,
        // and use it to transform the movement direction using the camera's orientation
        return cameraSelector.GetCameraTransform().TransformDirection(movement);
    }
}
