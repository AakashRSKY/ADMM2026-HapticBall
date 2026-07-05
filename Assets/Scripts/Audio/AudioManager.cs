using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private PanelUIManager panelUI;
    private AudioSourceData currentSource;
    private AudioSphereVisuals currentVisuals;
    
    [Header("Current Audio Settings")]
    [Range(0f, 1f)]
    public float volume = 0.8f;

    [Range(0f, 1f)]
    public float pitch = 0.5f;

    [Range(0f, 1f)]
    public float stereoPan = 0.6f;

    [Range(0f, 1f)]
    public float spatialBlend = 0.7f;

    private void Start()
    {
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }

    /*public void SelectSource(AudioSourceData source)
    {
        currentSource = source;
        currentVisuals = source.visuals;

        if (panelUI != null)
            panelUI.UpdatePanel(source);

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.volume = currentSource.volume;
            currentSource.audioSource.pitch = currentSource.pitch;
        }

        Debug.Log("Selected: " + currentSource.deviceName);
    }*/

    public void SelectSource(AudioSourceData source)
    {
        Debug.Log("ENTERED SelectSource");

        currentSource = source;

        Debug.Log(currentSource.deviceName);
    }

    public void SetVolume(float value)
    {
        Debug.Log("SetVolume called");

        if (currentSource == null)
        {
            Debug.LogError("CurrentSource is NULL");
            return;
        }

        Debug.Log("Current Source = " + currentSource.deviceName);
        currentSource.volume = value;

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.volume = value;
        }

        if (currentVisuals != null)
        {
            currentVisuals.SetVolume(value);
        }

        Debug.Log($"Volume = {value:F2}");
    }

    public void SetPitch(float value)
    {
        if (currentSource == null)
            return;

        currentSource.pitch = value;

        if (currentVisuals != null)
        {
            currentVisuals.SetPitch(value);
        }

        Debug.Log($"Pitch = {value:F2}");
    }

    public void SetStereoPan(float value)
    {
        if (currentSource == null)
            return;

        currentSource.stereoPan = value;

        if (currentVisuals != null)
        {
            currentVisuals.SetStereoPan(value);
        }

        Debug.Log($"Stereo Pan = {value:F2}");
    }

    public void SetSpatialBlend(float value)
    {
        if (currentSource == null)
            return;

        currentSource.spatialBlend = value;

        if (currentVisuals != null)
        {
            currentVisuals.SetSpatialBlend(value);
        }

        if (currentSource.audioSource != null)
        {
            currentSource.audioSource.spatialBlend = value;
        }

        Debug.Log($"Spatial Blend = {value:F2}");
    }
}