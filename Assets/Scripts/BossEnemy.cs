using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    [Header("Movimiento y Detección")]
    public Transform player;
    public float detectionRange = 20f;
    public float attackRange = 1.8f;
    public float moveSpeed = 2.4f;
    public float rotationSpeed = 6f;

    [Header("Combate")]
    public int damageAmount = 30;
    public float attackCooldown = 2.0f;

    private float nextAttackTime = 0f;
    private Animator anim;
    private bool isDefeated = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        if (player == null)
        {
            GameObject cat = GameObject.Find("catwalk");
            if (cat != null) player = cat.transform;
        }
    }

    private void Update()
    {
        if (isDefeated || (GameManager.Instance != null && GameManager.Instance.IsGameEnded) || player == null)
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0f;

            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            if (distanceToPlayer > attackRange)
                transform.position += direction * moveSpeed * Time.deltaTime;
            else if (Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    private void AttackPlayer()
    {
        if (anim != null) anim.SetTrigger("Attack");
        if (AudioFeedback.Instance != null) AudioFeedback.Instance.PlayHit();

        EnergySystem energy = player.GetComponent<EnergySystem>();
        if (energy != null)
            energy.TakeDamage(damageAmount);
    }

    public void DefeatBoss()
    {
        if (isDefeated) return;
        isDefeated = true;
        detectionRange = 0f;
        moveSpeed = 0f;

        if (anim != null) anim.Play("Death", 0, 0f);
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 1.4f);
    }
}