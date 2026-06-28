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

            case AudioParameter.Bass:
                audioManager.SetBass(value);
                break;

            case AudioParameter.Treble:
                audioManager.SetTreble(value);
                break;

            case AudioParameter.Pitch:
            audioManager.SetPitch(value);
            break;
        }
    }
}