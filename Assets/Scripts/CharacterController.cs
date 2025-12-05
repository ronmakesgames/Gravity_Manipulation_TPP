using UnityEngine;

public class CharacterController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 8f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;

    private Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();

        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody not found! Please add a Rigidbody component.");
        }

        // Create ground check point if not assigned
        if (groundCheck == null)
        {
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.parent = transform;

            // Try to position based on collider bounds
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                // Position slightly below the bottom of the collider
                float bottomY = col.bounds.min.y - transform.position.y;
                groundCheckObj.transform.localPosition = new Vector3(0, bottomY - 0.1f, 0);
            }
            else
            {
                // Fallback position if no collider found
                groundCheckObj.transform.localPosition = new Vector3(0, -1f, 0);
                Debug.LogWarning("No collider found on character. GroundCheck position may need manual adjustment.");
            }

            groundCheck = groundCheckObj.transform;
        }
    }

    void Update()
    {
        CheckGrounded();
        HandleJump();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }
    void UpdateAnimations()
    {
        bool isMoving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;

        anim.SetBool("isRunning", isMoving && isGrounded);
        anim.SetBool("isGrounded", isGrounded);
    }

    void HandleMovement()
    {
        // Get input
        float horizontal = Input.GetAxis("Horizontal"); // A/D keys
        float vertical = Input.GetAxis("Vertical");     // W/S keys

        // Calculate movement direction relative to character's orientation
        Vector3 moveDirection = (transform.right * horizontal + transform.forward * vertical).normalized;

        // Calculate desired movement velocity
        Vector3 targetVelocity = moveDirection * moveSpeed;

        // Smoothly change velocity while preserving gravity effects
        // Project current velocity onto the movement plane (perpendicular to character's up)
        Vector3 currentPlanarVelocity = Vector3.ProjectOnPlane(rb.linearVelocity, transform.up);
        Vector3 velocityChange = targetVelocity - currentPlanarVelocity;

        // Apply the velocity change as force to work with gravity
        rb.AddForce(velocityChange, ForceMode.VelocityChange);
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Reset vertical velocity before jumping
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            // Apply jump force in the character's up direction (works with gravity manipulation)
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
           
            anim.SetTrigger("jump");
            Debug.Log("Jump! Grounded: " + isGrounded);
        }
    }

    void CheckGrounded()
    {
        // Check if character is touching the ground
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }

    // Visualize ground check in editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}