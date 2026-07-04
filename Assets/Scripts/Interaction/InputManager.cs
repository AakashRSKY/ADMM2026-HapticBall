using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [SerializeField] private Transform grabPoint;

    private AudioSphereManager currentTarget;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Debug.Log("InputManager initialized.");
    }

    private void Update()
    {
        AudioSphereManager newTarget = null;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            newTarget = hit.collider.GetComponent<AudioSphereManager>();
        }

        // Update hover state only when the target changes
        if (newTarget != currentTarget)
        {
            if (currentTarget != null)
                currentTarget.SetTargeted(false);

            currentTarget = newTarget;

            if (currentTarget != null)
                currentTarget.SetTargeted(true);
        }

        // Grab with G
        if (currentTarget != null && Input.GetKeyDown(KeyCode.G))
        {
            currentTarget.Grab(grabPoint);
        }

        // Release with R
        if (currentTarget != null &&
            currentTarget.IsGrabbed() &&
            Input.GetKeyDown(KeyCode.R))
        {
            currentTarget.Release();
        }
    }
}