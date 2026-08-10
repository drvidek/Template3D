using UnityEngine;

public class CharacterWalk : MonoBehaviour
{
    public float speed = 3f;
    private PlayerCharacterInput characterInput;
    private CharacterMover characterMover;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
        characterInput = GetComponent<PlayerCharacterInput>();
    }

    // Update is called once per frame
    void Update()
    {
        characterMover.AddHorizontalMotion(characterInput.GetDirection() * speed);
    }
}