
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CatMovement : MonoBehaviour
{
    public float speed = 4.3f;
    public float rotationSpeed = 12f;
    public Transform cameraTransform;

    private Rigidbody rb;
    private Animator animator;
    private Vector3 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        if (Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform != null
            ? cameraTransform.forward
            : Vector3.forward;

        Vector3 right = cameraTransform != null
            ? cameraTransform.right
            : Vector3.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        movement = (forward * vertical + right * horizontal).normalized;

        if (animator != null)
            animator.SetBool("IsWalking", movement.magnitude > 0.1f);
    }

    void FixedUpdate()
    {
        if (movement.magnitude > 0.1f)
        {
            Vector3 newPosition =
                rb.position + movement * speed * Time.fixedDeltaTime;

            rb.MovePosition(newPosition);

            Quaternion targetRotation = Quaternion.LookRotation(movement);

            Quaternion newRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRotation);
        }
    }
}

