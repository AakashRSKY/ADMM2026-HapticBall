using UnityEngine;

public class AudioSourceData : MonoBehaviour
{
    [Header("Device Information")]
    public string deviceName = "Room Speaker";

    [Header("Audio Settings")]
    [Range(0f,1f)] public float volume = 0.8f;
    [Range(0f,1f)] public float bass = 0.5f;
    [Range(0f,1f)] public float treble = 0.6f;
    [Range(0.5f,2f)] public float pitch = 1f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioSphereVisuals visuals;
}