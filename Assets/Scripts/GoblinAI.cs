using UnityEngine;

public class GoblinAI : MonoBehaviour
{
    [Header("Detección y Movimiento")]
    public float detectionRange = 7f;
    public float attackRange = 1.4f;
    public float moveSpeed = 2.0f;
    public float rotationSpeed = 8f;

    [Header("Ataque")]
    public float attackCooldown = 1.5f;

    private Transform player;
    private Animator animator;
    private float nextAttackTime = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();

        CatMovement cat = FindFirstObjectByType<CatMovement>();
        if (cat != null)
        {
            player = cat.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > detectionRange)
        {
            if (animator != null) animator.SetBool("IsWalking", false);
            return;
        }

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (distance > attackRange)
        {
            transform.position += direction * moveSpeed * Time.deltaTime;
            if (animator != null) animator.SetBool("IsWalking", true);
        }
        else
        {
            if (animator != null) animator.SetBool("IsWalking", false);

            if (Time.time >= nextAttackTime)
            {
                if (animator != null) animator.SetTrigger("Attack");
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }
}