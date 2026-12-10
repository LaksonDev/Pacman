using System;
using UnityEngine;

public class RoundStartController : MonoBehaviour {

    public static event EventHandler OnRoundStarted;

    private bool isWaitingForStart;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticData() {
        OnRoundStarted = null;
    }

    private void OnEnable() {
        LevelManager.Instance.OnLevelLoaded += LevelManager_OnLevelLoaded;
        LevelManager.Instance.OnLevelCompleted += LevelManager_OnLevelCompleted;
    }

    private void Start() {
        PlayerInput.Instance.OnDirectionPressed += PlayerInput_OnDirectionPressed;
    }

    private void OnDisable() {
        if (LevelManager.Instance != null) {
            LevelManager.Instance.OnLevelLoaded -= LevelManager_OnLevelLoaded;
            LevelManager.Instance.OnLevelCompleted -= LevelManager_OnLevelCompleted;
        }

        if (PlayerInput.Instance != null) {
            PlayerInput.Instance.OnDirectionPressed -= PlayerInput_OnDirectionPressed;
        }
    }

    private void LevelManager_OnLevelLoaded(object sender, LevelManager.OnLevelLoadedEventArgs e) {
        isWaitingForStart = true;
    }

    private void LevelManager_OnLevelCompleted(object sender, LevelManager.OnLevelCompletedEventArgs e) {
        isWaitingForStart = false;
    }

    private void PlayerInput_OnDirectionPressed(object sender, PlayerInput.OnDirectionPressedEventArgs e) {
        if (!isWaitingForStart) return;
        if (GameManager.Instance.IsGamePaused()) return;

        if (e.GetDirection().x == 0f) return;

        isWaitingForStart = false;
        OnRoundStarted?.Invoke(this, EventArgs.Empty);
    }
}