using UnityEngine;
using UnityEngine.UI;

public class AudioSettingController : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private AudioParameter parameter;

    private void Start()
    {
        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnSliderChanged(float value)
    {
        switch (parameter)
        {
            case AudioParameter.Volume:
                audioManager.SetVolume(value);
                break;

            case AudioParameter.Pitch:
                audioManager.SetPitch(value);
                break;

            case AudioParameter.StereoPan:
                audioManager.SetStereoPan(value);
                break;

            case AudioParameter.SpatialBlend:
                audioManager.SetSpatialBlend(value);
            break;
        }
    }
}