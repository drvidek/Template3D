using UnityEngine;

public class CharacterJumper : MonoBehaviour
{
    private CharacterMover characterMover;

    public float jumpPower = 10f;

    private Vector3 motion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            TryToJump();
        }
    }

    void TryToJump()
    {
        if (characterMover.wasGrounded)
        {
            motion = characterMover.GetCurrentMotion();
            motion.y = jumpPower;
            characterMover.OverrideMotion(motion);
        }
    }
}
