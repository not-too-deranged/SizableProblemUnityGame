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

    [Header("Crawling")]
    public float crawlSpeed = 2f;
    public float crawlHeight = 0.7f;
    public float standHeight = 2f;

    private bool isCrawling;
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
    private static readonly int IsCrawlingHash = Animator.StringToHash("IsCrawling");

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.xKey.wasPressedThisFrame)
        {
            if (!isCrawling)
            {
                SetCrawl(true);
            }
            else if (CanStandUp())
            {
                SetCrawl(false);
            }
        }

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

        if (isGrounded && !isCrawling && keyboard.spaceKey.wasPressedThisFrame)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            lastGroundedTime = -100f; // prevent a double jump during the grace period
        }

        velocity.y += gravity * Time.deltaTime;

        float currentSpeed = isCrawling ? crawlSpeed : walkSpeed;
        Vector3 move = inputDirection * currentSpeed;

        controller.Move((move + new Vector3(0f, velocity.y, 0f)) * Time.deltaTime);

        if (animator != null)
        {
            bool moving = inputDirection.sqrMagnitude > 0.01f;

            animator.SetFloat(SpeedHash, moving ? 1f : 0f);
            animator.SetBool(IsGroundedHash, isGrounded);
            animator.SetBool(IsCrawlingHash, isCrawling);

            animator.speed = (isCrawling && !moving) ? 0f : 1f;
        }
    }

        void SetCrawl(bool crawl)
    {
        isCrawling = crawl;

        float height = crawl ? crawlHeight : standHeight;
        controller.height = height;
        controller.center = new Vector3(0f, height / 2f, 0f);
    }

    bool CanStandUp()
    {
        float radius = controller.radius * 0.9f;
        float startY = crawlHeight + 0.1f + radius;
        float endY = standHeight - radius;

        if (endY <= startY) return true;

        Vector3 bottom = transform.position + Vector3.up * startY;
        Vector3 top = transform.position + Vector3.up * endY;

        return !Physics.CheckCapsule(bottom, top, radius, ~0, QueryTriggerInteraction.Ignore);
    }
}