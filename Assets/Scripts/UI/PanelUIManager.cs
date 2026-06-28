using TMPro;
using UnityEngine;

public class PanelUIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text deviceTitle;
    [SerializeField] private TMP_Text connectionStatus;

    public void UpdatePanel(AudioSourceData source)
    {
        if (source == null)
            return;

        deviceTitle.text = source.deviceName;
        connectionStatus.text = "Connected";
    }
}