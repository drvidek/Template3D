using UnityEngine;

public class CharacterJetpack : MonoBehaviour
{
    [Tooltip("The fuel meter for the jetpack, based on how many seconds the jetpack can be used for.")]
    public Meter fuel;

    [Tooltip("The acceleration applied to the character while using the jetpack.")]
    public float acceleration = 15f;

    // Reference to the CharacterMover component
    private CharacterMover mover;

    private PlayerCharacterInput characterInput;

    void Start()
    {
        // Sercure references to the CharacterController and CharacterJump components attached to the same GameObject.
        mover = GetComponent<CharacterMover>();
        characterInput = GetComponent<PlayerCharacterInput>();
    }

    // Update is called once per frame
    void Update()
    {
        // If the character is currently grounded, fill the fuel meter and do nothing else.
        if (mover.wasGrounded)
        {
            fuel.Fill();
            return;
        }

        // If the Jump button (spacebar) is being held down, and we have fuel in the meter...
        if (characterInput.jump.IsHeld() && fuel.valueCurrent > 0)
        {
            // Adjust the fuel meter by the negative of the time that has passed since the last frame, to use up fuel over time.
            fuel.Adjust(-Time.deltaTime);

            // Apply acceleration to the character's y velocity, to make them move upwards while using the jetpack.
            mover.AddVerticalMotion(acceleration * Time.deltaTime);
        }
    }
}
