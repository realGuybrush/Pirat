using UnityEngine;

public class Jumping : MonoBehaviour
{
    [SerializeField]
    private AnimatorController animator;

    [SerializeField]
    private Rigidbody2D body;
    
    [SerializeField]
    private float jumpSpeed = 20f;

    [SerializeField]
    private LandTrigger land;

    public void Jump()
    {
        if (land.IsAirborne) return;
        body.AddForce(Vector2.up * jumpSpeed);
        if(animator != null)
        {
            animator.SetBoolTemporarily("Jump", true);
            animator.SetBoolTemporarily("Airborne", true);
        }
    }

    public bool IsJumping => land.IsAirborne;
}