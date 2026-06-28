using UnityEngine;

public class AudioOrbAnimator : MonoBehaviour
{
    [Header("Floating")]

    [Header("Orb Layers")]
    [SerializeField] private Transform energyCore;
    [SerializeField] private Transform energyShell;
    [SerializeField] private Transform glowLayer;

    [Header("Rotation")]
    [SerializeField] private float shellRotationSpeed = 5f;
   
    private void Start()
    {
        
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
    }
}