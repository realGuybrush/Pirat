using UnityEngine;

public class Jumping : MonoBehaviour
{
    [SerializeField]
    private AnimatorController animator;

    [SerializeField]
    private Rigidbody2D body;

    [SerializeField]
    private LandTrigger head, land;
    
    [SerializeField]
    private float jumpSpeed = 4;

    [SerializeField]
    private float jumpTicks = 3;

    private float jumpTimer;

    private void Awake()
    {
        head.OnLand += EndJumping;
        land.OnLand += EndJumping;
    }

    private void FixedUpdate()
    {
        JumpTimer();
    }

    private void JumpTimer()
    {
        if (jumpTimer > 0)
        {
            jumpTimer--;
        }
    }

    private void OnDestroy()
    {
        head.OnLand -= EndJumping;
        land.OnLand -= EndJumping;
    }

    public void StartJumping()
    {
        if (!land.IsAirborne)
            jumpTimer = jumpTicks;
    }
    
    public void JumpIfPossible()
    {
        if (jumpTimer <= 0) return;
        body.linearVelocity += new Vector2(0, jumpSpeed);
        if (animator == null) return;
        animator.SetBoolTemporarily("Jump", true);
        animator.SetBool("Airborne", true);
    }



    public void EndJumping()
    {
        jumpTimer = 0;
    }

    public bool IsJumping => land.IsAirborne;
}