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
    [SerializeField] private Slider bassSlider;
    [SerializeField] private Slider trebleSlider;
    [SerializeField] private Slider spatialSlider;

    public void UpdatePanel(AudioSourceData source)
    {
        if (source == null)
            return;

        deviceTitle.text = source.deviceName;
        connectionStatus.text = "Connected";

        volumeSlider.SetValueWithoutNotify(source.volume);
        bassSlider.SetValueWithoutNotify(source.bass);
        trebleSlider.SetValueWithoutNotify(source.treble);
        spatialSlider.SetValueWithoutNotify(source.spatialWidth);
    }
}