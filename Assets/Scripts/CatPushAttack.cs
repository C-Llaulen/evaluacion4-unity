using System.Collections;
using UnityEngine;

public class CatPushAttack : MonoBehaviour
{
    public float pushRange = 6.0f;
    public float pushDistance = 4.0f;
    public float pushDuration = 0.25f;
    public float attackCooldown = 0.5f;

    private float nextAttackTime = 0f;

    private void Start()
    {
        Debug.Log("=== EMPUJON CARGADO CORRECTAMENTE EN " + gameObject.name + " ===");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("=== TECLA Q DETECTADA ===");

            if (Time.time >= nextAttackTime)
            {
                PushNearbyEnemies();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    private void PushNearbyEnemies()
    {
        if (AudioFeedback.Instance != null)
            AudioFeedback.Instance.PlayHit();


        GoblinAI[] goblins = FindObjectsByType<GoblinAI>(FindObjectsSortMode.None);
        foreach (GoblinAI goblin in goblins)
        {
            float dist = Vector3.Distance(transform.position, goblin.transform.position);
            if (dist <= pushRange)
            {
                Debug.Log("Empujando a: " + goblin.name);
                StartCoroutine(PushRoutine(goblin.transform, goblin, pushDistance));
            }
        }


        HazardDamage[] hazards = FindObjectsByType<HazardDamage>(FindObjectsSortMode.None);
        foreach (HazardDamage hazard in hazards)
        {
            if (hazard.GetComponent<GoblinAI>() != null) continue; // ya fue empujado arriba

            float dist = Vector3.Distance(transform.position, hazard.transform.position);
            if (dist <= pushRange)
            {
                Debug.Log("Empujando hazard: " + hazard.name);
                StartCoroutine(PushRoutine(hazard.transform, null, pushDistance));
            }
        }


        BossEnemy[] bosses = FindObjectsByType<BossEnemy>(FindObjectsSortMode.None);
        foreach (BossEnemy boss in bosses)
        {
            float dist = Vector3.Distance(transform.position, boss.transform.position);
            if (dist <= pushRange)
            {
                Debug.Log("Empujando jefe: " + boss.name);
                StartCoroutine(PushRoutine(boss.transform, null, pushDistance * 0.7f));
            }
        }
    }

    private IEnumerator PushRoutine(Transform enemy, GoblinAI ai, float distance)
    {
        if (enemy == null) yield break;
        if (ai != null) ai.enabled = false;

        Vector3 dir = (enemy.position - transform.position).normalized;
        dir.y = 0f;
        if (dir == Vector3.zero) dir = transform.forward;

        float elapsed = 0f;
        float speed = distance / pushDuration;

        while (elapsed < pushDuration && enemy != null)
        {
            enemy.position += dir * speed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(0.4f);
        if (ai != null && enemy != null) ai.enabled = true;
    }
}