using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("GM Settings")]
    public static GameManager Instance;
    public GameObject loseScreen;
    public GameObject winScreen;

    private bool gameEnded = false;

    [Header("Pause Settings")]
public InputActionReference pauseAction;
public GameObject pausePanel;
private bool isPaused = false;

    private void Awake()
    {
        Instance = this;
    }

    public void GameOver()
    {
         gameEnded = true;

    isPaused = false;
    pausePanel.SetActive(false);
    
        loseScreen.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void GameWin()
{
    winScreen.SetActive(true);

    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;

    Time.timeScale = 0f;
}

private void OnEnable()
{
    if (pauseAction != null)
        pauseAction.action.Enable();
}

private void OnDisable()
{
    if (pauseAction != null)
        pauseAction.action.Disable();
}

private void TogglePause()
{
    isPaused = !isPaused;

    pausePanel.SetActive(isPaused);

    Time.timeScale = isPaused ? 0f : 1f;

    Cursor.lockState = isPaused
        ? CursorLockMode.None
        : CursorLockMode.Locked;

    Cursor.visible = isPaused;
}

private void Update()
{
    // Pause / Resume
    if (!gameEnded && pauseAction != null &&
        pauseAction.action.WasPressedThisFrame())
    {
        TogglePause();
    }

    // Win Condition
    if (!gameEnded &&
        GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
    {
        gameEnded = true;
        GameWin();
    }
}

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
  