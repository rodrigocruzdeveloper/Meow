using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{

    private Animator animator;
    private PlayerController playerController;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
    }
        
    void Update()
    {
        animator.SetInteger("pMovement", playerController.Movement());
        animator.SetBool("pGround", playerController.Grounded());
        animator.SetBool("pAttack", playerController.Attack());
    }


}
