using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject gestureGuide;

    [Header("Scene")]
    [SerializeField] private GameObject orchestraRoot;

    [SerializeField] private GameObject systemMenu;
    [SerializeField] private SaveManager saveManager;

    [SerializeField] private OrbPositionManager orbPositionManager;

    private void Start()
    {
        mainMenu.SetActive(true);
        gestureGuide.SetActive(false);
        orchestraRoot.SetActive(false);
        systemMenu.SetActive(false);
    }

    public void StartExperience()
    {
        // mainMenu.SetActive(false);
        mainMenuCanvas.SetActive(false);
        gestureGuide.SetActive(false);
        systemMenu.SetActive(false);

        orchestraRoot.SetActive(true);

        orbPositionManager.RandomizeOrbPositions();
    }

    public void OpenGestureGuide()
    {
        mainMenu.SetActive(false);
        gestureGuide.SetActive(true);
    }

    public void CloseGestureGuide()
    {
        gestureGuide.SetActive(false);
        mainMenu.SetActive(true);
    }

    private void Update()
    {
        if (!orchestraRoot.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            systemMenu.SetActive(!systemMenu.activeSelf);
        }
    }

    public void Resume()
    {
        systemMenu.SetActive(false);
    }

    public void ReturnToMainMenu()
    {
        systemMenu.SetActive(false);
        orchestraRoot.SetActive(false);
        gestureGuide.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void ContinueExperience()
    {
        mainMenu.SetActive(false);
        gestureGuide.SetActive(false);
        systemMenu.SetActive(false);

        orchestraRoot.SetActive(true);

        saveManager.LoadOrchestra();
    }
}