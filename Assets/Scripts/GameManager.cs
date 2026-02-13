using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool IsPaused = false;
    public bool gameOver = false;

    public int score = 0;
    public int highScore = 0;
    public int countLife = 0;

    public int currentLevel = 1;
    private const int maxLevel = 4;

    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI _highScore;
    [SerializeField] private TextMeshProUGUI lifeText;

    [SerializeField] private TextMeshProUGUI gameOverText;

    [SerializeField] private GameObject life1;
    [SerializeField] private GameObject life2;
    [SerializeField] private GameObject managerScene;
    [SerializeField] private GameObject textCoins;

    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject insertCoin;
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject play;
    [SerializeField] private GameObject explications;
    [SerializeField] private GameObject gameOverr;
    [SerializeField] private GameObject lifeCount;

    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private PixelPerfectCollision[] shields;

    public int playerShots = 0;

    private InputSystem_Actions controls;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        controls = new InputSystem_Actions();
        controls.UI.Pause.performed += ctx => Pause();
    }

    private void Start()
    {
        Restarte();
    }

    private void Restarte()
    {
        countLife = 3;
        lifeText.text = "3";
        GetHighScore();
        menu.SetActive(false);
        play.SetActive(false);
        gameOverr.SetActive(false);
        explications.SetActive(false);

        life1.SetActive(false);
        life2.SetActive(false);

        if (life1.activeSelf == false) life1.SetActive(true);
        if (life2.activeSelf == false) life2.SetActive(true);

        if (_highScore.ToString().Length <= 2)
        {
            _highScore.text = "00" + highScore.ToString();
            return;
        }

        if (_highScore.ToString().Length == 3)
        {
            _highScore.text = "0" + highScore.ToString();
            return;
        }

        _highScore.text = highScore.ToString();

        StartCoroutine(Restart());
    }

    private void OnEnable()
    {
        controls.UI.Pause.Enable();
    }

    private void OnDisable()
    {
        controls.UI.Pause.Disable();
    }

    private void Pause()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
    }

    public void AddScore(int points)
    {
        score += points;

        if (score.ToString().Length <= 2)
        {
            scoreUI.text = "00" + score.ToString();
            return;
        }

        if (score.ToString().Length == 3)
        {
            scoreUI.text = "0" + score.ToString();
            return;
        }

        scoreUI.text = score.ToString();
    }

    public void ResetScore() => score = 0;

    public void ConsumeLife()
    {
        countLife--;

        if (countLife == 2)
        {
            StartCoroutine(DestroyLife(life1));
        }
        else if (countLife == 1)
        {
            StartCoroutine(DestroyLife(life2));
        }
        else if (countLife == 0)
        {
            GameOver();
        }
    }

    private IEnumerator DestroyLife(GameObject c)
    {
        yield return new WaitForSeconds(1f);
        c.SetActive(false);
        lifeText.text = countLife.ToString();
        Instantiate(playerPrefab, new Vector3(-7.61f, -8.146f, 0f), Quaternion.identity);
    }

    public void GameOver()
    {
        gameOver = true;
        SaveScore();
        StartCoroutine(YouLose());
    }

    private IEnumerator YouLose()
    {
        life1.SetActive(false);
        life2.SetActive(false);
        lifeCount.SetActive(false);
        enemyManager.ClearAllEnemies();
        managerScene.SetActive(false);
        yield return new WaitForSeconds(1f);
        gameOverr.SetActive(true);
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("GameScene");
    }

    private IEnumerator Restart()
    {
        yield return new WaitForSeconds(0.1f);
        life1.SetActive(false);
        life2.SetActive(false);
        gameOverr.SetActive(false);
        lifeCount.SetActive(false);
        enemyManager.ClearAllEnemies();
        managerScene.SetActive(false);
        insertCoin.SetActive(true);
        textCoins.SetActive(true);
        yield return new WaitForSeconds(10f);
        textCoins.SetActive(false);
        insertCoin.SetActive(false);
        play.SetActive(true);
        yield return new WaitForSeconds(4);
        menu.SetActive(true);
        explications.SetActive(true);
        yield return new WaitForSeconds(7);
        menu.SetActive(false);
        explications.SetActive(false);
        play.SetActive(false);
        lifeCount.SetActive(true);
        life1.SetActive(true);
        countLife = 3;
        life2.SetActive(true);
        managerScene.SetActive(true);
        currentLevel = 1;
        StartCoroutine(NextLevel());
    }

    public void CompletedLevel()
    {
        currentLevel++;

        if (currentLevel > maxLevel)
        {
            currentLevel = 1;
        }

        StartCoroutine(NextLevel());
    }

    private IEnumerator NextLevel()
    {
        yield return new WaitForSeconds(1f);
        foreach (var shield in shields)
        {
            shield.ResetShield();
        }
        enemyManager.StartNextLevel(currentLevel);
    }

    private void SaveScore()
    {
        if (score > highScore)
        {
            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.Save();
        }
    }

    void GetHighScore()
    {
        highScore = PlayerPrefs.GetInt("Score", score);
    }
}
