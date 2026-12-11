
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text fragmentsText;
    public TMP_Text energyText;
    public TMP_Text messageText;

    public void UpdateFragments(int current, int total)
    {
        if (fragmentsText != null)
        {
            fragmentsText.text = "Fragmentos: " + current + "/" + total;
        }
    }

    public void UpdateEnergy(int current, int maximum)
    {
        if (energyText != null)
        {
            energyText.text = "Energía: " + current + "/" + maximum;
        }
    }

    public void ShowMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
            messageText.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }
    }

    public void ClearMessage()
    {
        if (messageText != null)
        {
            messageText.text = "";
            messageText.gameObject.SetActive(false);
        }
    }
}
