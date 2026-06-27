using UnityEngine;

/// <summary>
/// Manages all user interactions with virtual audio spheres,
/// including selection, grab, hold, release, and tap events.
/// </summary>
public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance;

    #region Unity Lifecycle

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        
        Debug.Log("InteractionManager initialized.");
    }

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
