using UnityEngine;

public class CharacterGravity : MonoBehaviour
{
    public float gravity = 9.8f;

    private CharacterMover characterMover;

    private Vector3 motion = new();

    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
    }

    void Update()
    {
        motion.y = characterMover.GetLastMovement().y - gravity * Time.deltaTime;
        if (characterMover.wasGrounded)
        {
            motion.y = -1f;
        }

        characterMover.AddMotion(motion);
    }
}
