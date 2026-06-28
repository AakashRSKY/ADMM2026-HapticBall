using UnityEngine;

public class AudioControlPanelAnimator : MonoBehaviour
{
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 targetScale;
    private Vector3 velocity;

    private bool visible;

    private void Awake()
    {
        targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        Vector3 desired = visible ? targetScale : Vector3.zero;

        transform.localScale = Vector3.SmoothDamp(
            transform.localScale,
            desired,
            ref velocity,
            smoothTime);
    }

    public void Show()
    {
        visible = true;
    }

    public void Hide()
    {
        visible = false;
    }
}