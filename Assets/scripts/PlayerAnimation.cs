using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterController controller;

    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 6f;

    private void Update()
    {
        // get horizontal movement speed
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;

        float animationSpeed;

        if (speed <= walkSpeed)
        {
            animationSpeed = speed / walkSpeed;
        }
        else
        {
            animationSpeed = 1f + Mathf.InverseLerp(walkSpeed, runSpeed, speed);
        }

        // update blend tree
        animator.SetFloat("Speed", animationSpeed, 0.1f, Time.deltaTime);
    }
}
