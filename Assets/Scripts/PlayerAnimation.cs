using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer sr;
    private PlayerMovement movement;
    private PlayerDead playerDead; // Added reference to the death script

    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        playerDead = GetComponent<PlayerDead>(); // Initialize it here
    }

    void Update()
    {
        // 1. Check if the player is dead. If they are, STOP here.
        // This prevents walking/running logic from overriding the Die trigger.
        if (playerDead != null && playerDead.IsDead) 
        {
            return; 
        }

        HandleFlip();
        HandleAnimations();
    }

    void HandleFlip()
    {
        if (movement.MoveX < 0) sr.flipX = true;
        else if (movement.MoveX > 0) sr.flipX = false;
    }

    void HandleAnimations()
    {
        bool isMoving = movement.MoveX != 0;
        bool isSprinting = movement.IsSprinting;

        if (!isMoving)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isRunning", false);
        }
        else
        {
            animator.SetBool("isWalking", !isSprinting);
            animator.SetBool("isRunning", isSprinting);
        }
    }
}