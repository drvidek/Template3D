using UnityEngine;

public class FollowerCharacterInput : CharacterInput
{
    public Transform target;
    protected override Vector3 GetRawDirection()
    {
        if (target != null)
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0;
            return direction.normalized;
        }
        return Vector3.zero;
    }
}
