using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject gestureGuide;

    [Header("Main Menu Position")]
    [SerializeField] private float menuDistance = 1.0f;
    [SerializeField] private float menuHeight = 1.4f;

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
        PositionMainMenu();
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

    /*private void Update()
    {
        if (!orchestraRoot.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            systemMenu.SetActive(!systemMenu.activeSelf);
        }
    }*/

    public void Resume()
    {
        systemMenu.SetActive(false);
    }

    public void ReturnToMainMenu()
    {
        systemMenu.SetActive(false);
        orchestraRoot.SetActive(false);
        gestureGuide.SetActive(false);

        PositionMainMenu();

        mainMenuCanvas.SetActive(true);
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

    private void PositionMainMenu()
    {
        Transform head = Camera.main.transform;

        Vector3 forward = head.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 position =
            head.position +
            forward * menuDistance;

        position.y = menuHeight;

        mainMenuCanvas.transform.position = position;

        mainMenuCanvas.transform.LookAt(
            new Vector3(
                head.position.x,
                menuHeight,
                head.position.z));

        mainMenuCanvas.transform.Rotate(0f, 180f, 0f);
    }
}