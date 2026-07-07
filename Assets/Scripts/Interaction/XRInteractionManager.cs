using UnityEngine;

public class XRInputManager : MonoBehaviour
{
    public static XRInputManager Instance;

    [SerializeField] private Camera xrCamera;
    [SerializeField] private float sphereCastRadius = 0.05f;
    [SerializeField] private float loseGraceTime = 0.15f;
    [SerializeField] private float maxDistance = 100f;

    private AudioSphereManager currentTarget;
    private float lostTargetTimer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Automatically find the XR camera if not assigned
        if (xrCamera == null)
            xrCamera = Camera.main;
    }

    private void Update()
    {
        if (xrCamera == null)
            return;

        AudioSphereManager newTarget = null;

        Ray ray = new Ray(
            xrCamera.transform.position,
            xrCamera.transform.forward);

        if (Physics.SphereCast(ray, sphereCastRadius, out RaycastHit hit, maxDistance))
        {
            newTarget = hit.collider.GetComponent<AudioSphereManager>();
        }

        if (newTarget != null)
        {
            // Found something this frame — reset the grace timer
            lostTargetTimer = 0f;

            if (newTarget != currentTarget)
            {
                if (currentTarget != null)
                    currentTarget.SetTargeted(false);

                currentTarget = newTarget;
                currentTarget.SetTargeted(true);
            }
        }
        else if (currentTarget != null)
        {
            // Nothing hit this frame — wait out the grace period before clearing
            lostTargetTimer += Time.deltaTime;

            if (lostTargetTimer >= loseGraceTime)
            {
                currentTarget.SetTargeted(false);
                currentTarget = null;
                lostTargetTimer = 0f;
            }
        }
    }
}