using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;
    public GameObject gameFinishedPanel;
    public TextMeshProUGUI cubeCountText;

    [Header("Cube Logic")]
    public int totalCubes;
    public int collectedCubes;

    [Header("Out of Bounds")]
    public GameObject player;

    private bool isGameOver = false;
    private bool isGameFinished = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        totalCubes = GameObject.FindGameObjectsWithTag("CubePoints").Length;
        collectedCubes = 0;

        if (cubeCountText != null)
            cubeCountText.text = $"Cubes collected: {collectedCubes}/{totalCubes}";

        gameOverPanel.SetActive(false);
        gameFinishedPanel.SetActive(false);

        Time.timeScale = 1f;

        // Setup collision detection on player
        if (player != null)
        {
            PlayerBoundsChecker checker = player.GetComponent<PlayerBoundsChecker>();
            if (checker == null)
            {
                checker = player.AddComponent<PlayerBoundsChecker>();
            }
            checker.gameManager = this;
        }
    }

    public void AddCube()
    {
        collectedCubes++;

        cubeCountText.text = $"Cubes collected: {collectedCubes}/{totalCubes}";

        // Player collected everything?
        if (collectedCubes >= totalCubes && !isGameFinished)
        {
            TriggerGameFinished();
        }
    }

    public void TriggerGameFinished()
    {
        if (isGameFinished) return;

        isGameFinished = true;
        Time.timeScale = 0f;

        gameFinishedPanel.SetActive(true);
    }

    public void TriggerGameOver()
    {
        if (isGameOver || isGameFinished) return; // Don't show if already finished

        isGameOver = true;
        Time.timeScale = 0f;

        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

// Helper class to detect player collision
public class PlayerBoundsChecker : MonoBehaviour
{
    [HideInInspector] public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bounds"))
        {
            if (gameManager != null)
            {
                gameManager.TriggerGameOver();
            }
        }
    }
}