using UnityEngine;

public class EnergySystem : MonoBehaviour
{
    public int maxEnergy = 100;
    public int currentEnergy = 0;
    private bool hasCollectedEnergy = false;

    private void Start()
    {
        currentEnergy = 0;
        hasCollectedEnergy = false;
        UpdateEnergyUI();
    }

    public void TakeDamage(int amount)
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameEnded || amount <= 0 || !hasCollectedEnergy)
            return;

        currentEnergy = Mathf.Max(0, currentEnergy - amount);
        UpdateEnergyUI();

        if (currentEnergy <= 0)
            GameManager.Instance.LoseGame();
        else if (AudioFeedback.Instance != null)
            AudioFeedback.Instance.PlayDamage();
    }

    public void RestoreEnergy(int amount)
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameEnded || amount <= 0)
            return;

        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
        if (currentEnergy > 0) hasCollectedEnergy = true;
        UpdateEnergyUI();
    }

    private void UpdateEnergyUI()
    {
        if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
            GameManager.Instance.uiManager.UpdateEnergy(currentEnergy, maxEnergy);
    }
}