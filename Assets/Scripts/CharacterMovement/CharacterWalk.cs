using UnityEngine;

public class CharacterWalk : CharacterMovementBehaviour
{
    public float speed = 3f;

    // Update is called once per frame
    void Update()
    {
        characterMover.AddHorizontalMotion(characterInput.GetDirection() * speed);
    }
}