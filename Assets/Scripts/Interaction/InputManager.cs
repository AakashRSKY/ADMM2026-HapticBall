using UnityEngine;

/// <summary>
/// Converts device-specific input (mouse, keyboard, hand tracking)
/// into generic interaction events used by the application.
/// </summary>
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

        // Only update target when it actually changes
        if (newTarget != currentTarget)
        {
            if (currentTarget != null)
                currentTarget.SetTargeted(false);

            currentTarget = newTarget;

            if (currentTarget != null)
                currentTarget.SetTargeted(true);
        }

        // Grab (Desktop = Left Mouse Button)
        if (currentTarget != null && Input.GetMouseButtonDown(0))
        {
            currentTarget.Grab(grabPoint);
        }

        // Release (Desktop = Mouse Button Release)
        if (Input.GetMouseButtonUp(0))
        {
            if (currentTarget != null)
            {
                currentTarget.Release();
            }
        }
    }
}