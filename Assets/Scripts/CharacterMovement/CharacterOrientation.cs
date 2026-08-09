using UnityEngine;

public class CharacterOrientation : MonoBehaviour
{
    public Transform relativeTransform;

    public Vector3 RelativeDirection(Vector3 baseDirection)
    {
        return relativeTransform.TransformDirection(baseDirection);
    }
}
