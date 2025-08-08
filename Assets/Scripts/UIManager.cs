using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles UI states and transitions between menus, game states, and player preferences.
/// </summary>
public enum gameState
{
    mainMenu,
    playing,
    pause,
    gameover
}

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject _MainMneu;
    public GameObject _SceneIcon;
    public GameObject _PauseMenu;
    public GameObject _GameOver;
    public GameObject countDown;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip respawnAudio;

    [Header("UI Elements")]
    public TextMeshProUGUI totalCoin;
    public TextMeshProUGUI countText;
    private int coinSum;
    public gameState currentState;

    public PlayerController playerController;

    void Start()
    {
        _GameOver.SetActive(false);
        _MainMneu.SetActive(true);
        _SceneIcon.SetActive(false);
        _PauseMenu.SetActive(false);
        countDown.SetActive(false);

        currentState = gameState.mainMenu;
        UpdateCoinGlobal();
        totalCoin.text = coinSum.ToString();
    }

    /// <summary>
    /// Loads saved coin score from PlayerPrefs and adds it to the current total.
    /// </summary>
    public void UpdateCoinGlobal()
    {
        coinSum += PlayerPrefs.GetInt("CoinScore", 0);
    }

    /// <summary>
    /// Adds to coin total and saves to PlayerPrefs.
    /// </summary>
    public void coinCount(int value)
    {
        coinSum += value;
        PlayerPrefs.SetInt("CoinScore", coinSum);
    }

    public int getTotalCoins()
    {
        return coinSum;
    }

    /// <summary>
    /// Starts the game from the main menu with a countdown.
    /// </summary>
    public void startgame()
    {
        currentState = gameState.pause;
        _GameOver.SetActive(false);
        _MainMneu.SetActive(false);
        _SceneIcon.SetActive(false);
        playerController.collectCoin = 0;
        startCoroutine();
    }

    /// <summary>
    /// Loads the saved player position and coin count.
    /// </summary>
    public void loadgame()
    {
        audioSource.PlayOneShot(respawnAudio);
        Debug.Log("LOAD GAME BUTTON PRESSED");

        if (PlayerPrefs.HasKey("PlayerZ"))
        {
            float x = PlayerPrefs.GetFloat("PlayerX");
            float y = PlayerPrefs.GetFloat("PlayerY");
            float z = PlayerPrefs.GetFloat("PlayerZ");

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = new Vector3(x, y, z);
                playerController = player.GetComponent<PlayerController>();
            }
            playerController.collectCoin = PlayerPrefs.GetInt("Collected Coins",0);
            _MainMneu.SetActive(false);
            _GameOver.SetActive(false);
            _PauseMenu.SetActive(false);
            _SceneIcon.SetActive(true);

            currentState = gameState.pause;
            startCoroutine();
        }
    }

    /// <summary>
    /// Quits the game application.
    /// </summary>
    public void quitgame()
    {
        Application.Quit();
    }

    /// <summary>
    /// Resumes the game from pause with countdown.
    /// </summary>
    public void resumegame()
    {
        _PauseMenu.SetActive(false);
        _SceneIcon.SetActive(true);
        startCoroutine();
        currentState = gameState.pause;
    }

    /// <summary>
    /// Pauses the game and shows pause menu.
    /// </summary>
    public void pausegame()
    {
        _PauseMenu.SetActive(true);
        _SceneIcon.SetActive(false);
        currentState = gameState.pause;
    }

    /// <summary>
    /// Returns to main menu and reloads the scene.
    /// </summary>
    public void mainmanue()
    {
        _MainMneu.SetActive(true);
        _PauseMenu.SetActive(false);
        _SceneIcon.SetActive(false);
        _GameOver.SetActive(false);

        currentState = gameState.pause;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Ends the game, saves data, and shows game over screen.
    /// </summary>
    public void gameOver()
    {
        currentState = gameState.gameover;
        _GameOver.SetActive(true);
        _SceneIcon.SetActive(false);
        _MainMneu.SetActive(false);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 pos = player.transform.position;

            PlayerPrefs.SetFloat("PlayerX", pos.x);
            PlayerPrefs.SetFloat("PlayerY", pos.y);
            PlayerPrefs.SetFloat("PlayerZ", pos.z - 7f);

            int coinScore = getTotalCoins();
            PlayerPrefs.SetInt("CoinScore", coinScore);

            PlayerPrefs.Save(); // Important to write changes
        }
    }

    /// <summary>
    /// Triggers countdown coroutine before gameplay begins.
    /// </summary>
    public void startCoroutine()
    {
        countDown.SetActive(true);
        StartCoroutine(countDownCoroutine());
    }

    /// <summary>
    /// Countdown animation for game start/resume.
    /// </summary>
    public IEnumerator countDownCoroutine()
    {
        countText.text = "3";
        yield return new WaitForSeconds(1);
        countText.text = "2";
        yield return new WaitForSeconds(1);
        countText.text = "1";
        yield return new WaitForSeconds(1);
        countText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        _GameOver.SetActive(false);
        _MainMneu.SetActive(false);
        _SceneIcon.SetActive(true);
        countDown.SetActive(false);
        currentState = gameState.playing;
    }
}
