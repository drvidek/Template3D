using UnityEngine;

// abstract - this class cannot be used directly, it must be inherited
public abstract class CharacterMovementBehaviour : MonoBehaviour
{
    // protected - this variable can only be accessed by this class and its subclasses
    protected CharacterInput characterInput;
    protected CharacterMover characterMover;

    // Awake is called once when the MonoBehaviour is created
    void Awake()
    {
        characterMover = GetComponent<CharacterMover>();
        characterInput = GetComponent<CharacterInput>();
    }
}
