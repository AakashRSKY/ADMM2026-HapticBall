using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelUIManager : MonoBehaviour
{
    [Header("Header")]
    [SerializeField] private TMP_Text deviceTitle;
    [SerializeField] private TMP_Text connectionStatus;

    [Header("Sliders")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider pitchSlider;
    [SerializeField] private Slider stereoPanSlider;
    [SerializeField] private Slider spatialBlendSlider;

    public void UpdatePanel(AudioSourceData source)
    {
        if (source == null)
            return;

        deviceTitle.text = source.deviceName;
        connectionStatus.text = "Connected";

        volumeSlider.SetValueWithoutNotify(source.volume);
        pitchSlider.SetValueWithoutNotify(source.pitch);
        stereoPanSlider.SetValueWithoutNotify(source.stereoPan);
        spatialBlendSlider.SetValueWithoutNotify(source.spatialBlend);
    }
}