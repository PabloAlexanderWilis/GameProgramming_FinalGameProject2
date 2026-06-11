using System.Collections;
using UnityEngine;

public enum GameState
{
    MainMenu,
    Playing,
    Pause,
    GameOver
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager instance;

    public GameObject mainMenuUI;
    public GameObject inGameMenuUI;
    public GameObject PauseMenuUI;
    public GameObject GameOverUI;

    public GameState currentState { get; private set; }

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ChangeState(GameState.MainMenu);
    }

    public void ChangeState(GameState newState)
    {
        //if (currentState == newState) return;

        StartCoroutine(TransitionToState(newState));

        currentState = newState;
    }

    public void ChangeToMainMenu()
    {
        ChangeState(GameState.MainMenu);
    }

    public void ChangeToPlaying()
    {
        var coinManager = FindObjectOfType<CoinManager>();
        if (coinManager != null)
        {
            coinManager.ResetCoins();
        }

        var scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            player.transform.position = new Vector3(0, 3, 0);
        }

        ChangeState(GameState.Playing);
    }
    public void ChangeToPause()
    {
        ChangeState(GameState.Pause);
    }

    public void ChangeToGameOver()
    {
        ChangeState(GameState.GameOver);
    }

    private IEnumerator TransitionToState(GameState newState)
    {
        if(newState != GameState.MainMenu)
        {
            yield return new WaitForSecondsRealtime(1);
        }

        currentState = newState;
        HandleStateChange();
    }

    private void HandleStateChange()
    {
        HideAllMenu();

        switch (currentState)
        {
            case GameState.MainMenu:
                Time.timeScale = 0;
                mainMenuUI.SetActive(true);
                AudioManager.instance.PlayMusic(AudioManager.instance.menuMusic);
                break;
            case GameState.Playing:
                inGameMenuUI.SetActive(true);
                Time.timeScale = 1;
                AudioManager.instance.PlayMusic(AudioManager.instance.inGameMusic);
                break;
            case GameState.Pause:
                PauseMenuUI.SetActive(true);
                Time.timeScale = 0;
                AudioManager.instance.PlayMusic(AudioManager.instance.menuMusic);
                break;
            case GameState.GameOver:
                GameOverUI.SetActive(true);
                Time.timeScale = 0;
                AudioManager.instance.PlayMusic(AudioManager.instance.menuMusic);
                break;
        }
    }

    private void HideAllMenu()
    {
        mainMenuUI.SetActive(false);
        inGameMenuUI.SetActive(false);
        PauseMenuUI.SetActive(false);
        GameOverUI.SetActive(false);
    }
}
