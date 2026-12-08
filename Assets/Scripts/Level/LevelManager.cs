using System;
using System.Collections;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class LevelManager : MonoBehaviour {
    
    public static LevelManager Instance { get; private set; }
    
    public event EventHandler<OnLevelLoadedEventArgs> OnLevelLoaded;
    public sealed class OnLevelLoadedEventArgs : EventArgs {
        private readonly Level level;
        private readonly int levelNumber;
        private readonly bool isRoundRestart;

        public OnLevelLoadedEventArgs(Level level, int levelNumber, bool isRoundRestart) {
            this.level = level;
            this.levelNumber = levelNumber;
            this.isRoundRestart = isRoundRestart;
        }

        public Level GetLevel() {
            return level;
        }

        public int GetLevelNumber() {
            return levelNumber;
        }
        
        public bool IsRoundRestart() {
            return isRoundRestart;
        }
    }

    public event EventHandler<OnLevelCompletedEventArgs> OnLevelCompleted;
    public sealed class OnLevelCompletedEventArgs : EventArgs {
        private readonly int levelNumber;

        public OnLevelCompletedEventArgs(int levelNumber) {
            this.levelNumber = levelNumber;
        }

        public int GetLevelNumber() {
            return levelNumber;
        }
    }

    [SerializeField] private LevelCatalogSO levelCatalogSO;
    [SerializeField] private PelletCounter pelletCounter;
    [SerializeField, Min(0)] private int startingLevelNumber;
    

    private Level currentLevel;
    private int currentLevelNumber;
    private bool isTransitioning;
    private bool isWaitingForRestartInput;
    private float roundRestartDelay = 3.5f;
    private float levelCompleteDelay = 2f;
    private float gameOverInputDelay = 2.5f;

    private void Awake() {
        Instance = this;
    }

    private void Start() {
        Player.Instance.OnLifeLost += Player_OnLifeLost;
        Player.Instance.OnGameOver += Player_OnGameOver;
        PlayerInput.Instance.OnConfirmPressed += PlayerInput_OnConfirmPressed;

        LoadLevel(startingLevelNumber);
    }

    private void PlayerInput_OnConfirmPressed(object sender, EventArgs e) {
        if (!isWaitingForRestartInput) return;
        if (GameManager.Instance.IsGamePaused()) return;

        isWaitingForRestartInput = false;
        RestartGame();
    }

    private IEnumerator LoadNextLevelRoutine() {
        yield return new WaitForSeconds(levelCompleteDelay);
        
        GameManager.Instance.AdvanceLevel();
        LoadLevel(currentLevelNumber + 1);
        isTransitioning = false;
    }

    private void LoadLevel(int levelNumber) {
        Level levelPrefab = levelCatalogSO.GetLevelPrefab(levelNumber);
        if (levelPrefab == null) return;
        
        UnloadCurrentLevel();
        
        pelletCounter.ResetCount();

        currentLevel = Instantiate(levelPrefab, Vector3.zero, Quaternion.identity);
        currentLevel.name = levelPrefab.name;
        currentLevelNumber = levelNumber;
        
        OnLevelLoaded?.Invoke(this, new OnLevelLoadedEventArgs(currentLevel, currentLevelNumber, false));
    }
    
    private void RestartGame() {
        ScoreManager.Instance.ResetScore();
        Player.Instance.ResetLives();
        GameManager.Instance.ResetLevel();
        LoadLevel(startingLevelNumber);
        isTransitioning = false;
    }

    private void UnloadCurrentLevel() {
        if (currentLevel == null) return;
        
        currentLevel.gameObject.SetActive(false);
        Destroy(currentLevel.gameObject);
        currentLevel = null;
    }

    private void OnEnable() {
        pelletCounter.OnAllPelletsEaten += PelletCounter_OnAllPelletsEaten;
    }

    private void OnDisable() {
        pelletCounter.OnAllPelletsEaten -= PelletCounter_OnAllPelletsEaten;
    }

    private void OnDestroy() {
        if (Player.Instance != null) {
            Player.Instance.OnLifeLost -= Player_OnLifeLost;
            Player.Instance.OnGameOver -= Player_OnGameOver;
        }

        if (PlayerInput.Instance != null) {
            PlayerInput.Instance.OnConfirmPressed -= PlayerInput_OnConfirmPressed;
        }

        if (Instance == this) {
            Instance = null;
        }
    }
    
    private void Player_OnLifeLost(object sender, EventArgs e) {
        if (isTransitioning) return;
        isTransitioning = true;

        StartCoroutine(RestartRoundRoutine());
    }

    private void Player_OnGameOver(object sender, EventArgs e) {
        if (isTransitioning) return;
        isTransitioning = true;

        StartCoroutine(GameOverRoutine());
    }
    
    private IEnumerator GameOverRoutine() {
        yield return new WaitForSeconds(gameOverInputDelay);

        isWaitingForRestartInput = true;
    }

    private IEnumerator RestartRoundRoutine() {
        yield return new WaitForSeconds(roundRestartDelay);

        OnLevelLoaded?.Invoke(this, new OnLevelLoadedEventArgs(currentLevel, currentLevelNumber, true));
        isTransitioning = false;
    }

    private void PelletCounter_OnAllPelletsEaten(object sender, EventArgs e) {
        if (isTransitioning) return;
        isTransitioning = true;
        
        OnLevelCompleted?.Invoke(this, new OnLevelCompletedEventArgs(currentLevelNumber));
        StartCoroutine(LoadNextLevelRoutine());
    }

    public Level GetCurentLevel() {
        return currentLevel;
    }

    public int GetCurrentLevelNumber() {
        return currentLevelNumber;
    }
}
