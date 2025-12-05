using UnityEngine;

public class GravityManipulation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject hologramBase;
    [SerializeField] private Transform mainCharacter;

    [Header("Gravity Settings")]
    [SerializeField] private float gravityStrength = 20f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float wallStickDistance = 0.5f;
    [SerializeField] private float maxRaycastDistance = 10f;
    [SerializeField] private LayerMask wallLayer;

    [Header("Hologram Settings")]
    [SerializeField] private float hologramDistance = 1f;
    [SerializeField] private float hologramHeightOffset = 0.5f;

    private Vector3 currentGravityDirection = Vector3.down;
    private Vector3 previewGravityDirection = Vector3.down;
    private bool isPreviewingGravity = false;
    private Rigidbody rb;
    private Quaternion targetRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Set up rigidbody
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        targetRotation = transform.rotation;

        // Hide hologram initially
        if (hologramBase != null)
        {
            hologramBase.SetActive(false);
        }
    }

    void Update()
    {
        HandleGravityPreview();
        HandleGravityChange();
    }

    void FixedUpdate()
    {
        ApplyCustomGravity();
        SmoothRotateCharacter();
    }

    void HandleGravityPreview()
    {
        Vector3 inputDirection = Vector3.zero;
        bool anyArrowPressed = false;

        // Check arrow key inputs
        if (Input.GetKey(KeyCode.UpArrow))
        {
            inputDirection = transform.forward;
            anyArrowPressed = true;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            inputDirection = -transform.forward;
            anyArrowPressed = true;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            inputDirection = -transform.right;
            anyArrowPressed = true;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            inputDirection = transform.right;
            anyArrowPressed = true;
        }

        if (anyArrowPressed)
        {
            previewGravityDirection = inputDirection.normalized;
            isPreviewingGravity = true;
            ShowHologramPreview();
        }
        else
        {
            isPreviewingGravity = false;
            HideHologram();
        }
    }

    void HandleGravityChange()
    {
        if (Input.GetKeyDown(KeyCode.Return) && isPreviewingGravity)
        {
            // Check if there's a wall in the preview direction
            RaycastHit hit;
            if (Physics.Raycast(transform.position, previewGravityDirection, out hit, maxRaycastDistance, wallLayer))
            {
                // Set new gravity direction
                currentGravityDirection = previewGravityDirection;

                // Calculate rotation to align character with new gravity
                CalculateTargetRotation();

                // Stick to wall immediately
                StickToWall(hit);

                Debug.Log("Gravity changed to: " + currentGravityDirection + " | Hit: " + hit.collider.name);
            }
            else
            {
                Debug.Log("No wall detected in that direction!");
            }
        }
    }

    void ApplyCustomGravity()
    {
        rb.AddForce(currentGravityDirection * gravityStrength, ForceMode.Acceleration);
    }

    void CalculateTargetRotation()
    {
        // Calculate the rotation needed to align character's "up" with opposite of gravity
        Vector3 targetUp = -currentGravityDirection;
        Vector3 targetForward = Vector3.ProjectOnPlane(transform.forward, targetUp).normalized;

        if (targetForward.magnitude < 0.1f)
        {
            targetForward = Vector3.ProjectOnPlane(Vector3.forward, targetUp).normalized;
        }

        targetRotation = Quaternion.LookRotation(targetForward, targetUp);
    }

    void SmoothRotateCharacter()
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * rotationSpeed);
    }

    void StickToWall(RaycastHit hit)
    {
        // Position character close to the wall
        Vector3 stickPosition = hit.point - currentGravityDirection * wallStickDistance;
        transform.position = stickPosition;

        // Completely reset velocity when sticking to wall for instant snap
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void ShowHologramPreview()
    {
        if (hologramBase == null) return;

        hologramBase.SetActive(true);

        // Position hologram slightly in front in the preview direction
        Vector3 hologramPosition = transform.position + previewGravityDirection * hologramDistance;

        // Add a slight upward offset so it doesn't overlap exactly with the character
        hologramPosition += transform.up * hologramHeightOffset;

        hologramBase.transform.position = hologramPosition;

        // Rotate hologram to match preview orientation
        Vector3 hologramUp = -previewGravityDirection;
        Vector3 hologramForward = Vector3.ProjectOnPlane(transform.forward, hologramUp).normalized;

        if (hologramForward.magnitude < 0.1f)
        {
            hologramForward = Vector3.ProjectOnPlane(Vector3.forward, hologramUp).normalized;
        }

        hologramBase.transform.rotation = Quaternion.LookRotation(hologramForward, hologramUp);
    }

    void HideHologram()
    {
        if (hologramBase != null)
        {
            hologramBase.SetActive(false);
        }
    }
}