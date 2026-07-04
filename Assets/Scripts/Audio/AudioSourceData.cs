using UnityEngine;

public class AudioSourceData : MonoBehaviour
{
    [Header("Device Information")]
    public string deviceName = "Melody";

    [Header("Audio Settings")]
    [Range(0f,1f)] public float volume = 0.8f;
    [Range(0f,1f)] public float pitch = 0.5f;
    [Range(0f,1f)] public float stereoPan = 0.6f;
    [Range(0f,1f)] public float spatialBlend = 0.7f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioSphereVisuals visuals;
}