using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class RedCube : MonoBehaviour
{
    private MovementType movementMode = MovementType.None;

    [Header("Inscribed")]
    public float moveForce = 25f;
    public float airControlMultiplier = 0.8f;
    public float jumpForce = 10f;
    public float jumpDetection = 0.5f;
    public float maxSpeed = 5f;
    public float cubeSize = 1f;
    public float groundCheckDistance = 0.1f;
    public LayerMask collisionLayers;

    [Header("State")]
    private bool isTouchingLayerObject = false;
    private bool jumpPressed = false;

    private Rigidbody rb;
    private PlayerControls controls;
    private Vector2 moveInput;

    void Awake()
    {
        if (controls == null) controls = new PlayerControls();

        controls.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;
        controls.Gameplay.Jump.performed += ctx => jumpPressed = true;

        controls.Gameplay.SwitchView.performed += ctx =>
        {
            if (movementMode == MovementType.Paper)
            {
                FollowCam.SWITCH_VIEW();
                UpdateConstraintsForView(FollowCam.CURRENT_VIEW);
            }
        };

        rb = GetComponent<Rigidbody>();
        rb.constraints =
                    RigidbodyConstraints.FreezeRotationX |
                    RigidbodyConstraints.FreezeRotationY |
                    RigidbodyConstraints.FreezePositionZ;
    }

    void OnEnable()
    {
        if (controls != null) controls.Enable();
    }
    void OnDisable()
    {
        if (controls != null) controls.Disable();
    }

    void FixedUpdate()
    {
        switch (movementMode)
        {
            default:
                HandleRotate();
                break;
        }

        HandleJump();
    }

    public void SetMovementMove(MovementType mode)
    {
        movementMode = mode;
    }

    public void UpdateConstraintsForView(FollowCam.eView view)
    {
        if (rb == null) return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 rot = rb.rotation.eulerAngles;
        rot.x = 0f;
        rot.y = 0f;
        rot.z = 0f;
        rb.rotation = Quaternion.Euler(rot);

        switch (view)
        {
            case FollowCam.eView.front:
                rb.constraints =
                    RigidbodyConstraints.FreezePositionZ |
                    RigidbodyConstraints.FreezeRotationX |
                    RigidbodyConstraints.FreezeRotationY;
                break;

            case FollowCam.eView.side:
                rb.constraints =
                    RigidbodyConstraints.FreezePositionX |
                    RigidbodyConstraints.FreezeRotationY |
                    RigidbodyConstraints.FreezeRotationZ;
                break;
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        if ((collisionLayers.value & (1 << collision.gameObject.layer)) != 0) isTouchingLayerObject = true;
    }

    void OnCollisionStay(Collision collision)
    {
        if ((collisionLayers.value & (1 << collision.gameObject.layer)) != 0) isTouchingLayerObject = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if ((collisionLayers.value & (1 << collision.gameObject.layer)) != 0) isTouchingLayerObject = false;
    }

    void HandleRotate()
    {
        if (rb == null) return;

        Vector3 direction = Vector3.zero;

        // Determine axis based on current view
        switch (FollowCam.CURRENT_VIEW)
        {
            case FollowCam.eView.front:
                if (moveInput.x < -0.1f) direction += Vector3.left;
                else if (moveInput.x > 0.1f) direction += Vector3.right;
                break;

            case FollowCam.eView.side:
                if (moveInput.x < -0.1f) direction += Vector3.forward;
                else if (moveInput.x > 0.1f) direction += Vector3.back;
                break;
        }

        if (direction != Vector3.zero)
        {
            float forceScale = isTouchingLayerObject ? 1f : airControlMultiplier;

            // Apply horizontal force
            Vector3 appliedForce = direction.normalized * moveForce * forceScale;
            rb.AddForce(appliedForce, ForceMode.Acceleration);

            // Apply subtle torque
            float torqueScale = isTouchingLayerObject ? 0.05f : 0.01f;
            Vector3 torque = new Vector3(0, 0, -direction.x) * moveForce * torqueScale;
            rb.AddTorque(torque, ForceMode.Force);
        }

        // Clamp velocity on relevant axes
        Vector3 horizontalVelocity = Vector3.zero;
        switch (FollowCam.CURRENT_VIEW)
        {
            case FollowCam.eView.front: horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, 0); break;
            case FollowCam.eView.side: horizontalVelocity = new Vector3(0, 0, rb.linearVelocity.z); break;
        }

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            Vector3 limitedVelocity = horizontalVelocity.normalized * maxSpeed;
            switch (FollowCam.CURRENT_VIEW)
            {
                case FollowCam.eView.front: rb.linearVelocity = new Vector3(limitedVelocity.x, rb.linearVelocity.y, 0); break;
                case FollowCam.eView.side: rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, limitedVelocity.z); break;
            }
        }

        // Clamp angular velocity
        float maxAngularVel = 100f;
        if (rb.angularVelocity.magnitude > maxAngularVel)
            rb.angularVelocity = rb.angularVelocity.normalized * maxAngularVel;
    }

    bool CanJump()
    {
        if (rb == null) return false;

        float radius = cubeSize * 0.5f + jumpDetection;
        Vector3 center = transform.position;

        Collider[] hits = Physics.OverlapSphere(center, radius, collisionLayers);

        foreach (var hit in hits)
        {
            if (hit.gameObject == gameObject) continue;
            if (hit.bounds.max.y <= transform.position.y) return true;
        }

        return false;
    }

    void HandleJump()
    {
        if (jumpPressed && rb != null)
        {
            if (CanJump()) rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpPressed = false;
        }
    }

    public MovementType CurrentMovementMode => movementMode;
}
