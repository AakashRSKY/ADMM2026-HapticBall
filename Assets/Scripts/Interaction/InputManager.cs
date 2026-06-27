using UnityEngine;

/// <summary>
/// Converts device-specific input (mouse, keyboard, hand tracking)
/// into generic interaction events used by the application.
/// </summary>
public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private AudioSphereManager currentTarget;
    [SerializeField] private Transform grabPoint;

    private void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit;

        // Remove previous target
        if (currentTarget != null)
        {
            currentTarget.SetTargeted(false);
            currentTarget = null;
        }

        // Check what the ray is hitting
        if (Physics.Raycast(ray, out hit))
        {
            AudioSphereManager sphere =
                hit.collider.GetComponent<AudioSphereManager>();

            if (sphere != null)
            {
                currentTarget = sphere;
                currentTarget.SetTargeted(true);

                if (Input.GetMouseButtonDown(0))
                {
                    InteractionManager.Instance.SelectSphere(currentTarget);
                }

                if (Input.GetKeyDown(KeyCode.G))
                {
                    currentTarget.Grab(grabPoint);
                }

                if (Input.GetKeyDown(KeyCode.R))
                {
                    currentTarget.Release();
                }
            }
        }
    }
}