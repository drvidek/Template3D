using UnityEngine;

public class CharacterJumper : MonoBehaviour
{
    private CharacterMover characterMover;
    private PlayerCharacterInput characterInput;

    public float jumpPower = 10f;

    //private Vector3 motion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
        characterInput = GetComponent<PlayerCharacterInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (characterInput.jump.WasPressed())
        {
            TryToJump();
        }
    }

    void TryToJump()
    {
        if (characterMover.wasGrounded)
        {
            // motion = characterMover.movementThisFrame;
            // motion.y = jumpPower;
            characterMover.SetVerticalMotion(jumpPower);
        }
    }
}
