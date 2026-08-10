using UnityEngine;

public class CharacterOrientation : MonoBehaviour
{
    public Transform basis;

    public void Start()
    {
        if (!basis)
        {
            basis = GetComponent<CameraSelector>().GetCameraTransform();
        }
    }

    public Vector3 Reorient(Vector3 baseDirection)
    {
        // Change the input direction based on the transform's local direction
        Vector3 relativeDirection = basis.TransformDirection(baseDirection);

        // Get rid of any up/down influence
        relativeDirection.y = 0;

        // Correct the magnitude of the new direction
        relativeDirection = relativeDirection.normalized * baseDirection.magnitude;

        return relativeDirection;
    }
}
