using System;
using UnityEngine;

public class Jumping : MonoBehaviour
{
    [SerializeField]
    private AnimatorController animator;

    [SerializeField]
    private Rigidbody2D body;

    [SerializeField]
    private LandTrigger land;
    
    [SerializeField]
    private float jumpSpeed = 100f;

    [SerializeField]
    private float jumpTime = 1f;

    private float jumpTimer;

    private void Awake()
    {
        land.OnLand += EndJumping;
    }

    private void Update()
    {
        JumpTimer();
    }

    private void JumpTimer()
    {
        if (jumpTimer > 0)
        {
            jumpTimer -= Time.deltaTime;
            if(jumpTimer <= 0)
            {
                jumpTimer = 0f;
            }
        }
    }

    private void OnDestroy()
    {
        land.OnLand -= EndJumping;
    }

    public void StartJumping()
    {
        if (!land.IsAirborne)
            jumpTimer = jumpTime;
    }
    
    public void JumpIfPossible()
    {
        if (jumpTimer <= 0f) return;
        body.AddForce(Vector2.up * jumpSpeed);
        if (animator == null) return;
        animator.SetBoolTemporarily("Jump", true);
        animator.SetBool("Airborne", true);
    }



    public void EndJumping()
    {
        jumpTimer = 0f;
    }

    public bool IsJumping => land.IsAirborne;
}