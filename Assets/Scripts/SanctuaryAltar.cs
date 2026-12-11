
using UnityEngine;

public class SanctuaryAltar : MonoBehaviour
{
    public void Activate()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.AllFragmentsCollected())
        {
            GameManager.Instance.WinGame();
        }
        else
        {
            int remaining =
                GameManager.Instance.totalFragments -
                GameManager.Instance.fragmentsCollected;

            string message =
                "Aún necesitas " + remaining + " fragmentos.";

            Debug.Log(message);

            if (GameManager.Instance.uiManager != null)
                GameManager.Instance.uiManager.ShowMessage(message);
        }
    }
}
