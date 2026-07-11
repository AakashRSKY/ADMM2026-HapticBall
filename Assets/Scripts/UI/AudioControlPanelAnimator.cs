using UnityEngine;

public class AudioControlPanelAnimator : MonoBehaviour
{
    [SerializeField] private float smoothTime = 0.15f;

    [Header("Panel Placement")]
    [Header("Panel Placement")]
    [SerializeField] private Vector3 panelOffset = new Vector3(-0.01f, 0.20f, 0f);
    [SerializeField] private Vector3 panelRotationOffset = new Vector3(15f, -20f, 0f);
    [SerializeField] private float panelHeightOffset = -0.15f;

    [SerializeField] private Transform xrCamera;

    private Vector3 targetScale;
    private Vector3 scaleVelocity;

    private bool visible;

    private void Awake()
    {
        targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        // Scale animation
        Vector3 desiredScale = visible ? targetScale : Vector3.zero;

        transform.localScale = Vector3.SmoothDamp(
            transform.localScale,
            desiredScale,
            ref scaleVelocity,
            smoothTime);
    }

    public void Show(Transform orb)
    {
        Vector3 forward = xrCamera.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 position =
            orb.position +
            right * panelOffset.x +
            Vector3.up * panelOffset.y +
            forward * panelOffset.z;
        
        // Keep panel at a comfortable height
        position.y = xrCamera.position.y + panelHeightOffset;

        transform.position = position;

        Vector3 lookDirection =
            xrCamera.position - transform.position;
        lookDirection.y = 0f;

        transform.rotation = Quaternion.LookRotation(lookDirection);

        // Depending on how your canvas is oriented, you may need:
        transform.Rotate(0f, 180f, 0f);
        transform.Rotate(panelRotationOffset);

        visible = true;
    }

    public void Hide()
    {
        visible = false;
    }
}