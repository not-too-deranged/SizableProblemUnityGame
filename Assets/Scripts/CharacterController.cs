using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class BasicWalker : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("Running")]
    public float runSpeed = 10f;
  

    [Header("Jumping")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Crawling")]
    public float crawlSpeed = 2f;
    public float crawlHeight = 0.7f;
    public float standHeight = 2f;

    [Header("Grounding")]
    public float groundedStickForce = -5f;
    public float coyoteTime = 0.15f;

    [Header("Push / Pull")]
    public Key grabKey = Key.E;
    public float grabReach = 1.5f;
    public float grabSpeed = 1.5f;
    public LayerMask grabMask = ~0;
    public bool debugLogs = true;
    public Rigidbody GrabbedRb => grabbedRb;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isCrawling;
    private float lastGroundedTime;
    private bool isRunning;

    private Rigidbody grabbedRb;
    private Collider[] grabbedCols;
    private Vector3 grabDirection;
    private bool wasKinematic;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int IsCrawlingHash = Animator.StringToHash("IsCrawling");
    private static readonly int IsPushingHash = Animator.StringToHash("IsPushing");
    private static readonly int IsPullingHash = Animator.StringToHash("IsPulling");
    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");


    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (Time.timeScale == 0f) return;

        // Crawl toggle (X), blocked while grabbing
        if (keyboard.xKey.wasPressedThisFrame && grabbedRb == null)
        {
            if (!isCrawling) SetCrawl(true);
            else if (CanStandUp()) SetCrawl(false);
        }

        // Grab / release
        if (keyboard[grabKey].wasPressedThisFrame)
        {
            if (grabbedRb == null) TryGrab();
            else Release();
        }

        // Grounding
        bool touching = controller.isGrounded;
        if (touching) lastGroundedTime = Time.time;
        isGrounded = (Time.time - lastGroundedTime) <= coyoteTime;

        if (touching && velocity.y < 0f)
            velocity.y = groundedStickForce;

        // Input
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

        // Rotation (locked while grabbing)
        if (grabbedRb == null && inputDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Jump
        if (isGrounded && !isCrawling && grabbedRb == null && keyboard.spaceKey.wasPressedThisFrame)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            lastGroundedTime = -100f;
        }

        velocity.y += gravity * Time.deltaTime;

        // Horizontal movement
        bool moving = inputDirection.sqrMagnitude > 0.01f;
        isRunning = keyboard.rKey.isPressed && moving && !isCrawling && grabbedRb == null;

        float currentSpeed = isCrawling ? crawlSpeed : (isRunning ? runSpeed : walkSpeed);
        Vector3 move = inputDirection * currentSpeed;
            

        float axis = 0f;
        if (grabbedRb != null)
        {
            axis = Vector3.Dot(inputDirection, grabDirection); 
            move = grabDirection * axis * grabSpeed;

            /*if (debugLogs && Mathf.Abs(axis) > 0.01f)
                Debug.Log("axis: " + axis + " dir: " + grabDirection);*/
        }

        Vector3 before = transform.position;
        controller.Move((move + new Vector3(0f, velocity.y, 0f)) * Time.deltaTime);

        if (grabbedRb != null)
        {
            Vector3 delta = transform.position - before;
            delta.y = 0f;
            grabbedRb.transform.position += delta;
        }

        // Animator
        if (animator != null)
        {
            bool pushing = grabbedRb != null && axis > 0.1f;
            bool pulling = grabbedRb != null && axis < -0.1f;

            animator.SetFloat(SpeedHash, moving && grabbedRb == null ? 1f : 0f);
            animator.SetBool(IsGroundedHash, isGrounded);
            animator.SetBool(IsCrawlingHash, isCrawling);
            animator.SetBool(IsRunningHash, isRunning);
            animator.SetBool(IsPushingHash, pushing);
            animator.SetBool(IsPullingHash, pulling);

            bool freeze = (isCrawling && !moving) || (grabbedRb != null && !pushing && !pulling);
            animator.speed = freeze ? 0f : 1f;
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

    void TryGrab()
    {
        if (debugLogs) Debug.Log("TryGrab called");
        if (isCrawling || !isGrounded) return;

        Vector3 origin = transform.position + Vector3.up * 0.5f;
        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, grabReach, grabMask, QueryTriggerInteraction.Ignore)
            && hit.rigidbody != null)
        {
            var collectible = hit.collider.GetComponentInParent<CollectibleItem>();
            if (collectible != null)
            {
                collectible.Collect();
                return; // goes straight to the inventory, nothing is carried
            }

            grabbedRb = hit.rigidbody;
            grabbedCols = grabbedRb.GetComponentsInChildren<Collider>();

            grabDirection = -hit.normal;
            grabDirection.y = 0f;
            grabDirection.Normalize();

            transform.rotation = Quaternion.LookRotation(grabDirection);

            wasKinematic = grabbedRb.isKinematic;
            grabbedRb.isKinematic = true;

            foreach (var c in grabbedCols)
                Physics.IgnoreCollision(controller, c, true);

            if (debugLogs) Debug.Log("Grabbed " + grabbedRb.name);
        }
        else if (debugLogs)
        {
            Debug.Log("Grab failed: nothing with a Rigidbody in front");
        }
    }
    void Release()
    {
        if (grabbedRb == null) return;

        foreach (var c in grabbedCols)
            Physics.IgnoreCollision(controller, c, false);

        grabbedRb.isKinematic = wasKinematic;
        grabbedRb = null;
        grabbedCols = null;
    }
}