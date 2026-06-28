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

    private Vector3 glowStartPosition;

    private void Start()
    {
        if (glowLayer != null)
            glowStartPosition = glowLayer.localPosition;
    }

    private void Update()
    {
        // Rotate the shell
        if (energyShell != null)
        {
            energyShell.Rotate(
                0f,
                shellRotationSpeed * Time.deltaTime,
                0f,
                Space.Self);
        }

        // Float only the glow layer
        if (glowLayer != null)
        {
            Vector3 position = glowStartPosition;

            position.y += Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;

            glowLayer.localPosition = position;
        }
    }
}