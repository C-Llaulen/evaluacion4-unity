
using UnityEngine;

public class FragmentCollectible : MonoBehaviour
{
    private bool collected = false;

    [Header("Energy Reward")]
    public int energyReward = 25;

    public void Collect()
    {
        if (collected)
            return;

        if (GameManager.Instance == null)
            return;

        collected = true;

        GameManager.Instance.CollectFragment();

        // Recuperar energía del jugador
        EnergySystem energy = FindFirstObjectByType<EnergySystem>();

        if (energy != null)
        {
            energy.RestoreEnergy(energyReward);
        }

        Destroy(gameObject);
    }
}
