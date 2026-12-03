using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class BasicWalker : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("Jumping")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;

    public float groundedStickForce = -5f;
    public float coyoteTime = 0.15f;
    private float lastGroundedTime;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;


        bool touching = controller.isGrounded;
        if (touching) lastGroundedTime = Time.time;
        isGrounded = (Time.time - lastGroundedTime) <= coyoteTime;

        if (touching && velocity.y < 0f)
            velocity.y = groundedStickForce;

        float x = 0f, z = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)  x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)  z -= 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)    z += 1f;

        Vector3 inputDirection = new Vector3(x, 0f, z).normalized;

        Camera cam = Camera.main;
        if (cam != null && inputDirection.sqrMagnitude > 0.01f)
        {
            Vector3 fwd = cam.transform.forward;
            fwd.y = 0f;
            fwd.Normalize();

            Vector3 right = cam.transform.right;
            right.y = 0f;
            right.Normalize();

            inputDirection = (fwd * inputDirection.z + right * inputDirection.x).normalized;
        }
        else
        {
            inputDirection = inputDirection.normalized;
        }

        if (inputDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (isGrounded && keyboard.spaceKey.wasPressedThisFrame)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            lastGroundedTime = -100f; // prevent a double jump during the grace period
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 move = inputDirection * walkSpeed;
        controller.Move((move + new Vector3(0f, velocity.y, 0f)) * Time.deltaTime);

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, inputDirection.sqrMagnitude > 0.01f ? 1f : 0f);
            animator.SetBool(IsGroundedHash, isGrounded);
        }
    }
}