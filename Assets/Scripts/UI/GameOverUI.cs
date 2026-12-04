using System;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI gameOverTextMesh;
    [SerializeField] private TextMeshProUGUI continueTextMesh;

    private void Awake() {
        gameOverTextMesh.enabled = false;
        continueTextMesh.enabled = false;
    }

    private void Start() {
        Player.Instance.OnGameOver += Player_OnGameOver;
        LevelManager.Instance.OnLevelLoaded += LevelManager_OnLevelLoaded;
    }

    private void OnDestroy() {
        if (Player.Instance != null) {
            Player.Instance.OnGameOver -= Player_OnGameOver;
        }

        if (LevelManager.Instance != null) {
            LevelManager.Instance.OnLevelLoaded -= LevelManager_OnLevelLoaded;
        }
    }

    private void Player_OnGameOver(object sender, EventArgs e) {
        gameOverTextMesh.enabled = true;
        continueTextMesh.enabled = true;
    }

    private void LevelManager_OnLevelLoaded(object sender, LevelManager.OnLevelLoadedEventArgs e) {
        gameOverTextMesh.enabled = false;
        continueTextMesh.enabled = false;
    }
}