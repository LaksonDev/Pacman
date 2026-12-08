using System;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour {

    private const string HIGH_SCORE_KEY = "HighScore";

    [SerializeField] private TextMeshProUGUI scoreTextMesh;
    [SerializeField] private TextMeshProUGUI highScoreTextMesh;

    private int highScore;
    private bool isHighScoreDirty;

    private void Start() {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);

        int currentScore = ScoreManager.Instance.GetScore();
        TryRaiseHighScore(currentScore);

        ScoreManager.Instance.OnScoreChanged += ScoreManager_OnScoreChanged;
        Player.Instance.OnGameOver += Player_OnGameOver;

        UpdateScoreVisual(currentScore);
        UpdateHighScoreVisual();
    }

    private void OnDisable() {
        FlushHighScore();
    }

    private void OnDestroy() {
        if (ScoreManager.Instance != null) {
            ScoreManager.Instance.OnScoreChanged -= ScoreManager_OnScoreChanged;
        }

        if (Player.Instance != null) {
            
            Player.Instance.OnGameOver -= Player_OnGameOver;}
    }
    
    private void OnApplicationFocus(bool hasFocus) {
        if (!hasFocus) FlushHighScore();
    }

    private void OnApplicationPause(bool isPaused) {
        if (isPaused) FlushHighScore();
    }

    private void OnApplicationQuit() {
        FlushHighScore();
    }
    
    private void Player_OnGameOver(object sender, EventArgs e) {
        FlushHighScore();
    }

    private void ScoreManager_OnScoreChanged(object sender, EventArgs e) {
        int currentScore = ScoreManager.Instance.GetScore();

        UpdateScoreVisual(currentScore);

        if (TryRaiseHighScore(currentScore)) {
            UpdateHighScoreVisual();
        }
    }

    private bool TryRaiseHighScore(int currentScore) {
        if (currentScore <= highScore) return false;

        highScore = currentScore;
        isHighScoreDirty = true;
        return true;
    }

    private void FlushHighScore() {
        if (!isHighScoreDirty) return;

        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();
        isHighScoreDirty = false;
    }

    private void UpdateScoreVisual(int currentScore) {
        scoreTextMesh.text = currentScore.ToString();
    }

    private void UpdateHighScoreVisual() {
        highScoreTextMesh.text = highScore.ToString();
    }
}