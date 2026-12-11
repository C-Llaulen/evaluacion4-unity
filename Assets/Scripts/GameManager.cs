using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public int fragmentsCollected = 0;
    public int totalFragments = 4;

    [Header("References")]
    public UIManager uiManager;
    public AudioFeedback audioFeedback;

    private bool gameEnded = false;

    public bool IsGameEnded
    {
        get { return gameEnded; }
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        Time.timeScale = 1f;

        fragmentsCollected = 0;
        gameEnded = false;

        if (uiManager != null)
        {
            uiManager.UpdateFragments(
                fragmentsCollected,
                totalFragments
            );

            uiManager.UpdateEnergy(0, 100);
            uiManager.ShowMessage("");
        }
    }

    public void CollectFragment()
    {
        if (gameEnded || fragmentsCollected >= totalFragments)
            return;

        fragmentsCollected++;

        Debug.Log("Fragmentos: " + fragmentsCollected + "/" + totalFragments);

        if (uiManager != null)
        {
            uiManager.UpdateFragments(
                fragmentsCollected,
                totalFragments
            );
        }

        if (audioFeedback != null)
            audioFeedback.PlayCollect();
    }

    public bool AllFragmentsCollected()
    {
        return fragmentsCollected >= totalFragments;
    }

    public void WinGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        Debug.Log("¡VICTORIA! El santuario ha recuperado su magia.");

        BossEnemy boss = FindFirstObjectByType<BossEnemy>();
        if (boss != null)
        {
            boss.DefeatBoss();
        }

        if (uiManager != null)
            uiManager.ShowMessage("¡El santuario ha sido restaurado!");

        if (audioFeedback != null)
            audioFeedback.PlayWin();

        Invoke(nameof(FreezeOnWin), 1.5f);
    }

    private void FreezeOnWin()
    {
        Time.timeScale = 0f;
    }

    public void LoseGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        Debug.Log("DERROTA: La magia se ha dispersado.");

        if (uiManager != null)
            uiManager.ShowMessage("La magia se ha dispersado...");

        if (audioFeedback != null)
            audioFeedback.PlayLose();

        Time.timeScale = 0f;
    }
}