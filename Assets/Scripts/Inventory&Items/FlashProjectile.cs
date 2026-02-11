using UnityEngine;

public class FlashProjectile : Projectile
{
    [SerializeField]
    private AnimatorController animator;

    protected override void SetVelocity(Vector3 movingDirection)
    {
        thisBody.linearVelocity = movingDirection * speed;
    }

    public void SetAnimationDirection(Vector2 directionVector)
    {
        string direction = "";
        if (directionVector.x > 0) direction = "Right";
        if (directionVector.x < 0) direction = "Left";
        if (directionVector.y > 0) direction = "Up";
        if (directionVector.y < 0) direction = "Down";
        animator.SetBoolTemporarily(direction, true, lifeTime * 0.9f);
    }

}