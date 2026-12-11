using UnityEngine;

public class BossArchTrigger : MonoBehaviour
{
    [Header("Referencias de Fase Final")]
    public GameObject spiderBoss;
    private bool bossSpawned = false;

    private void Start()
    {
        if (spiderBoss != null) spiderBoss.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (bossSpawned || other.GetComponentInParent<PlayerInteraction>() == null)
            return;

        if (GameManager.Instance != null && GameManager.Instance.AllFragmentsCollected())
        {
            bossSpawned = true;
            if (AudioFeedback.Instance != null) AudioFeedback.Instance.PlayArch();
            if (spiderBoss != null) spiderBoss.SetActive(true);

            HazardDamage[] allGoblins = FindObjectsByType<HazardDamage>(FindObjectsSortMode.None);
            foreach (HazardDamage goblin in allGoblins)
                goblin.gameObject.SetActive(false);

            if (GameManager.Instance.uiManager != null)
                GameManager.Instance.uiManager.ShowMessage("¡El guardián del santuario ha despertado!");
        }
        else if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
        {
            GameManager.Instance.uiManager.ShowMessage("Necesitas los 4 fragmentos para cruzar el portal.");
        }
    }
}