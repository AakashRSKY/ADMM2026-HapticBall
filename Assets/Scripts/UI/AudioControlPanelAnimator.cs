using UnityEngine;

public class AudioControlPanelAnimator : MonoBehaviour
{
    [SerializeField] private float smoothTime = 0.15f;
    /*[SerializeField] private float followSpeed = 12f;
    [SerializeField] private float rotationSpeed = 12f;*/
    /*[SerializeField]
    private Vector3 panelOffset = new Vector3(-0.8f, 0.4f, -1.75f);*/

    private Vector3 targetScale;
    private Vector3 scaleVelocity;

    private bool visible;

    private Transform followTarget;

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

        // Follow the assigned target
        if (visible && followTarget != null)
        {
            /*transform.position =
                followTarget.position +
                followTarget.TransformDirection(panelOffset);*/
            
            /*transform.position =
                followTarget.position
                + followTarget.right * -0.80f
                + followTarget.up * 0.4f
                + followTarget.forward * -1.75f;*/
            
            transform.position = followTarget.position;
            transform.rotation = followTarget.rotation;

            transform.LookAt(Camera.main.transform);
            transform.Rotate(0f, 180f, 0f);

            Debug.Log(followTarget.name);
        }
    }

    public void Show(Transform target)
    {
        followTarget = target;
        visible = true;
    }

    public void Hide()
    {
        visible = false;
        followTarget = null;
    }
}