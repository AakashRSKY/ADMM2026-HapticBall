using UnityEngine;

public class AudioSphereVisuals : MonoBehaviour
{
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.05f;

    private Vector3 initialScale;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    public void Pulse(bool active)
    {
        enabled = active;

        if (!active)
            transform.localScale = initialScale;
    }

    private void Update()
    {
        float scale =
            1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        transform.localScale = initialScale * scale;
    }
}