using UnityEngine;

public class PlayerCharacterInput : MonoBehaviour
{
    // The direction determined by inputs, modified based on the orientation
    public Vector3 directionInput;

    public InputButton jump = new InputButton("Jump");

    // Whether or not a new input has been read this frame
    private bool directionStored;

    // How to orient the input direction, if at all
    private CharacterOrientation characterOrientation;

    void Start()
    {
        characterOrientation = GetComponent<CharacterOrientation>();
    }

    void LateUpdate()
    {
        // Indicate we are ready for a new direction next frame
        directionStored = false;
    }

    public Vector3 GetDirection()
    {
        // If we haven't stored a direction this frame...
        if (!directionStored)
        {
            // Mark that we're storing a direction this frame
            directionStored = true;

            // Get the input from the user
            directionInput = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

            // If we have an orientation to consider...
            if (characterOrientation)
            {
                // Reorient our direction with it
                directionInput = characterOrientation.Reorient(directionInput);
            }
        }

        // Return the direction we calculated (or already stored)
        return directionInput;
    }
}
