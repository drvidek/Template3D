using UnityEngine;

public class CharacterWalk : MonoBehaviour
{
    [Tooltip("The source of the movement input. If left empty, the character will not move.")]
    public CharacterInput characterInput;

    public float speed = 3f;

    private CharacterMover characterMover;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
        characterInput = GetComponent<CharacterInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!characterInput)
        {
            return;
        }
        characterMover.AddMotion(characterInput.movementInput * speed);
    }
}