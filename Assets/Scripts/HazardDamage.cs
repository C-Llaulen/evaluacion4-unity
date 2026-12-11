using UnityEngine;

public class HazardDamage : MonoBehaviour
{
    public int damage = 15;
    public float damageCooldown = 1.2f;
    private float nextDamageTime = 0f;

    private void OnTriggerEnter(Collider other)
    {
        AplicarGolpe(other);
    }

    private void OnTriggerStay(Collider other)
    {
        AplicarGolpe(other);
    }

    private void AplicarGolpe(Collider other)
    {
        if (Time.time < nextDamageTime)
            return;

        EnergySystem energy = other.GetComponentInParent<EnergySystem>();
        if (energy == null)
            return;

        if (GameManager.Instance == null || GameManager.Instance.IsGameEnded)
            return;

        nextDamageTime = Time.time + damageCooldown;
        energy.TakeDamage(damage);

        if (AudioFeedback.Instance != null)
            AudioFeedback.Instance.PlayDamage();

        Debug.Log("¡Peligro! El jugador recibió " + damage + " de daño.");
    }
}
