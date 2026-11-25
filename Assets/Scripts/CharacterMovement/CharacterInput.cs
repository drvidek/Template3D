using UnityEngine;

public abstract class CharacterInput : MonoBehaviour
{
    // The direction determined by inputs, modified based on the orientation
    public Vector3 directionInput;

    // Whether or not a new input has been read this frame
    private bool directionStored;

    // How to orient the input direction, if at all
    private CharacterOrientation characterOrientation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        characterOrientation = GetComponent<CharacterOrientation>();
    }
    void LateUpdate()
    {
        // Indicate we are ready for a new direction next frame
        directionStored = false;
    }

    /// <summary>
    /// Get the current input direction, taking orientation into account if a CharacterOrientation component is present
    /// </summary>
    /// <returns></returns>
    public Vector3 GetDirection()
    {
        // If we haven't stored a direction this frame...
        if (!directionStored)
        {
            directionInput = GetRawDirection();
            if (characterOrientation != null)
            {
                directionInput = characterOrientation.Reorient(directionInput);
            }
            directionStored = true;
        }

        return directionInput;
    }

    /// <summary>
    /// Override to determine how this character input chooses a direction
    /// </summary>
    protected abstract Vector3 GetRawDirection();
}
