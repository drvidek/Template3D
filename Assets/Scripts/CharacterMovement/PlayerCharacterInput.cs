using UnityEngine;

public class PlayerCharacterInput : CharacterInput
{
    [Tooltip("The transform that will be used to orient the character's movement, such as a camera. If left empty, the character will move in world space.")]
    public Transform directionReference;

    void Start()
    {
        // From the camera selector, get the transform of the current camera to use as our direction reference for movement.
        directionReference = GetComponent<CameraSelector>().GetCameraTransform();
    }

    void Update()
    {
        movementInput = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        if (directionReference)
        {
            movementInput = directionReference.TransformDirection(movementInput);
        }
    }
}
