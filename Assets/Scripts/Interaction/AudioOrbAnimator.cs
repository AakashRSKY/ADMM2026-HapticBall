using UnityEngine;

public class AudioOrbAnimator : MonoBehaviour
{
    [Header("Floating")]
    [SerializeField] private float floatAmplitude = 0.02f;
    [SerializeField] private float floatSpeed = 1f;
    [Header("Orb Layers")]
    [SerializeField] private Transform energyCore;
    [SerializeField] private Transform energyShell;
    [SerializeField] private Transform glowLayer;

    [Header("Rotation")]
    [SerializeField] private float shellRotationSpeed = 5f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        Vector3 position = startPosition;

        position.y += Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;

        transform.localPosition = position;
        if (energyShell != null)
        {
            energyShell.Rotate(
                0f,
                shellRotationSpeed * Time.deltaTime,
                0f,
                Space.Self);
        }
    }
}