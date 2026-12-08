using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour {

    public static GameManager Instance { get; private set; }

    public event EventHandler OnLevelChanged;

    public event EventHandler<OnPauseChangedEventArgs> OnPauseChanged;
    public sealed class OnPauseChangedEventArgs : EventArgs {
        private readonly bool isPaused;

        public OnPauseChangedEventArgs(bool isPaused) {
            this.isPaused = isPaused;
        }

        public bool IsPaused() {
            return isPaused;
        }
    }

    [SerializeField] private LevelTableSO levelTableSO;
    [SerializeField] private byte startingLevel;

    private byte currentLevel;
    private LevelTier currentTier;

    private bool isGamePaused;
    
    private int timeStopRequestCount;

    private void Awake() {
        Instance = this;

        currentLevel = startingLevel;
        currentTier = levelTableSO.GetTierFromLevel(currentLevel);

        isGamePaused = false;
        timeStopRequestCount = 0;
        ApplyTimeScale();
    }

    private void Start() {
        PlayerInput.Instance.OnPausePressed += PlayerInput_OnPausePressed;
    }

    private void OnDestroy() {
        if (PlayerInput.Instance != null) {
            PlayerInput.Instance.OnPausePressed -= PlayerInput_OnPausePressed;
        }

        Time.timeScale = 1f;

        if (Instance == this) {
            Instance = null;
        }
    }

    public void AdvanceLevel() {
        currentLevel++;
        currentTier = levelTableSO.GetTierFromLevel(currentLevel);

        OnLevelChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ResetLevel() {
        currentLevel = startingLevel;
        currentTier = levelTableSO.GetTierFromLevel(currentLevel);

        OnLevelChanged?.Invoke(this, EventArgs.Empty);
    }

    public void TogglePause() {
        isGamePaused = !isGamePaused;
        ApplyTimeScale();

        OnPauseChanged?.Invoke(this, new OnPauseChangedEventArgs(isGamePaused));
    }

    public void RequestTimeStop() {
        timeStopRequestCount++;
        ApplyTimeScale();
    }

    public void ReleaseTimeStop() {
        timeStopRequestCount = Mathf.Max(0, timeStopRequestCount - 1);
        ApplyTimeScale();
    }

    private void ApplyTimeScale() {
        bool isTimeStopped = isGamePaused || timeStopRequestCount > 0;
        Time.timeScale = isTimeStopped ? 0f : 1f;
    }

    private void PlayerInput_OnPausePressed(object sender, EventArgs e) {
        TogglePause();
    }

    public bool IsGamePaused() {
        return isGamePaused;
    }

    public byte GetCurrentLevel() {
        return currentLevel;
    }

    public LevelTier GetCurrentTier() {
        return currentTier;
    }
}