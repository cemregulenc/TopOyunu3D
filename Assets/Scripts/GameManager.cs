using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TextMeshProUGUI scoreText;
    public GameObject winTextObject;

    private int collectedCount = 0;
    private int totalCollectibles;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        totalCollectibles = GameObject.FindGameObjectsWithTag("Collectible").Length;
        if (winTextObject != null)
            winTextObject.SetActive(false);

        UpdateScoreUI();
    }

    public void AddScore()
    {
        collectedCount++;
        UpdateScoreUI();

        if (collectedCount >= totalCollectibles)
        {
            NextLevelOrWin();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            int levelNum = SceneManager.GetActiveScene().buildIndex + 1;
            scoreText.text = "Seviye: " + levelNum + " | Skor: " + collectedCount + " / " + totalCollectibles;
        }
    }

    void NextLevelOrWin()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            if (winTextObject != null)
                winTextObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}