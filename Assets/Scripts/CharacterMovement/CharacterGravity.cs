using UnityEngine;

public class CharacterGravity : MonoBehaviour
{
    public float gravity = 9.8f;

    private CharacterMover characterMover;
    private PlayerCharacterInput characterInput;

    //private Vector3 motion = new();

    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
        characterInput = GetComponent<PlayerCharacterInput>();
    }

    void Update()
    {
        if (characterInput.jump.IsHeld() && characterMover.wasGrounded)
        {
            return;
        }

        // If the character was grounded...
        if (characterMover.wasGrounded)
        {
            // Just use a very slight downward pull
            characterMover.SetVerticalMotion(-1f);
        }

        // Override motion from the mover
        characterMover.AddVerticalMotion(-gravity * Time.deltaTime);
    }
}
