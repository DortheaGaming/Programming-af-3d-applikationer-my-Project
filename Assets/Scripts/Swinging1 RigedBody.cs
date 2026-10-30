using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwingingRiged : MonoBehaviour
{
    private bool canSwing = false;

    [SerializeField] private GameObject swinganchorPrefab;
    [SerializeField] private float anchorForwardDistance = 0f;
    [SerializeField] private float anchorHeight = 0f;

    private GameObject currentAnchor;
    private LineRenderer Web;

    private ThirdPersonController controller;
    private Rigidbody playerRb;
    private SpringJoint ropeJoint;

    [SerializeField] private float swingGravity = 20f;
    [SerializeField] private float initialSwingSpeed = 5f;
    [SerializeField] private float swingSteeringStrength = 10f;

    private bool firstSwing = true;

    private void Start()
    {
        Web = GetComponent<LineRenderer>();
        controller = GetComponent<ThirdPersonController>();
        playerRb = GetComponent<Rigidbody>();

        if (playerRb == null)
        {
            Debug.LogError("Swinging requires a Rigidbody!");
            enabled = false;
            return;
        }

        // Let the Rigidbody handle rotation separately.
        playerRb.freezeRotation = true;
    }

    private void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (canSwing == false)
            {
                Debug.Log("You cannot swing right now.");
                return;
            }

            Debug.Log("You can swing!");
            SetAnchor();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            EndSwing();
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("NoSwing"))
        {
            canSwing = false;
            EndSwing();
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("NoSwing"))
        {
            canSwing = true;
        }
    }

    private void FixedUpdate()
    {
        if (currentAnchor == null || controller.IsSwinging == false)
        {
            return;
        }

        Transform cameraTransform = Camera.main.transform;

        Vector3 steeringDirection = cameraTransform.forward;

        // Steering force, restricted to the plane perpendicular
        // to the rope so it does not pull directly along the rope.
        Vector3 anchorPosition = ropeJoint.connectedAnchor;
        Vector3 directionFromAnchor =
            (playerRb.position - anchorPosition).normalized;

        Vector3 steeringForce = Vector3.ProjectOnPlane(
            steeringDirection,
            directionFromAnchor
        );

        if (steeringForce.sqrMagnitude > 0f)
        {
            playerRb.AddForce(
                steeringForce.normalized * swingSteeringStrength,
                ForceMode.Acceleration
            );
        }

        // Additional gravity for swinging.
        // Set swingGravity to 0 to use only Unity's normal gravity.
        playerRb.AddForce(
            Vector3.down * swingGravity,
            ForceMode.Acceleration
        );
    }

    private void LateUpdate()
    {
        if (currentAnchor == null)
        {
            Web.enabled = false;
            return;
        }

        Web.enabled = true;
        Web.SetPosition(0, transform.position + Vector3.up * 1.6f);
        Web.SetPosition(1, currentAnchor.transform.position);
    }

    private void SetAnchor()
    {
        Vector3 anchorPosition =
            transform.position
            + transform.forward * anchorForwardDistance
            + Vector3.up * anchorHeight;

        if (currentAnchor != null)
        {
            Destroy(currentAnchor);
        }

        if (ropeJoint != null)
        {
            Destroy(ropeJoint);
        }

        currentAnchor = Instantiate(
            swinganchorPrefab,
            anchorPosition,
            Quaternion.identity
        );

        if (firstSwing == true)
        {
            playerRb.position += Vector3.up * 3.7f;
            firstSwing = false;
        }

        ropeJoint = gameObject.AddComponent<SpringJoint>();
        ropeJoint.autoConfigureConnectedAnchor = false;
        ropeJoint.connectedAnchor = currentAnchor.transform.position;

        float ropeLength = Vector3.Distance(
            playerRb.position + Vector3.up * 1.6f,
            currentAnchor.transform.position
        );

        // Keep the rope at a fixed length rather than letting it stretch.
        ropeJoint.maxDistance = ropeLength;
        ropeJoint.minDistance = ropeLength;
        ropeJoint.spring = 0f;
        ropeJoint.damper = 0f;
        ropeJoint.enableCollision = true;

        // Give the player an initial tangent velocity.
        Vector3 directionFromAnchor =
            (playerRb.position - anchorPosition).normalized;

        Vector3 swingDirection = Vector3.ProjectOnPlane(
            transform.forward,
            directionFromAnchor
        ).normalized;

        playerRb.linearVelocity = swingDirection * initialSwingSpeed;

        controller.IsSwinging = true;
    }

    private void EndSwing()
    {
        if (ropeJoint != null)
        {
            Destroy(ropeJoint);
            ropeJoint = null;
        }

        if (currentAnchor != null)
        {
            Destroy(currentAnchor);
            currentAnchor = null;
        }

        firstSwing = true;

        if (controller != null)
        {
            controller.IsSwinging = false;
        }
    }
}


