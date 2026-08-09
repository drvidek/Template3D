using UnityEngine;

public class PlayerCharacterInput : MonoBehaviour
{
    // The direction determined by inputs, modified based on the orientation
    public Vector3 directionInput;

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

    public bool GetJumpPressed()
    {
        return Input.GetButtonDown("Jump");
    }

    public Vector3 GetDirection()
    {
        // If we haven't stored a direction this frame...
        if (!directionStored)
        {
            // Mark that we're storing a direction this frame
            directionStored = true;

            // Get the raw input from the user
            Vector3 rawInput = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            directionInput = rawInput;

            // If we have an orientation to consider...
            if (characterOrientation)
            {
                // Reorient our direction with it
                directionInput = characterOrientation.RelativeDirection(rawInput);

                // Get rid of any up/down influence
                directionInput.y = 0;

                // Use the raw input's magnitude with the reoriented direction
                directionInput = directionInput.normalized * rawInput.magnitude;
            }
        }

        // Return the direction we calculated (or already stored)
        return directionInput;
    }
}
