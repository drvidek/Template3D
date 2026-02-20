using UnityEngine;

public class CharacterWalk : MonoBehaviour
{
    public float speed = 3f;

    private CharacterMover characterMover;

    private Vector3 movement = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterMover = GetComponent<CharacterMover>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxis("Horizontal");
        movement.z = Input.GetAxis("Vertical");

        characterMover.AddMotion(movement * speed);
    }
}