using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreBlinkUI : MonoBehaviour {
    
    [SerializeField] private TextMeshProUGUI[] textMeshes = new TextMeshProUGUI[2];
    [SerializeField, Min(0.05f)] private float blinkInterval = 0.25f;

    private Coroutine blinkRoutine;

    private void OnEnable() {
        LevelManager.Instance.OnLevelCompleted += LevelManager_OnLevelCompleted;
        LevelManager.Instance.OnLevelLoaded += LevelManager_OnLevelLoaded;
    }

    private void OnDisable() {
        if (LevelManager.Instance != null) {
            LevelManager.Instance.OnLevelCompleted -= LevelManager_OnLevelCompleted;
            LevelManager.Instance.OnLevelLoaded -= LevelManager_OnLevelLoaded;
        }

        StopBlinking();
    }

    private void LevelManager_OnLevelCompleted(object sender, LevelManager.OnLevelCompletedEventArgs e) {
        StopBlinking();
        blinkRoutine = StartCoroutine(BlinkRoutine());
    }

    private void LevelManager_OnLevelLoaded(object sender, LevelManager.OnLevelLoadedEventArgs e) {
        StopBlinking();
    }

    private void StopBlinking() {
        if (blinkRoutine != null) {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }
        
        foreach (TextMeshProUGUI textMesh in textMeshes) {
            if (textMesh != null) {
                textMesh.enabled = true;
            }
        }
    }

    private IEnumerator BlinkRoutine() {
        float startTime = Time.time;

        while (true) {
            int phase = Mathf.FloorToInt((Time.time - startTime) / blinkInterval);
            foreach (TextMeshProUGUI textMesh in textMeshes) {
                if (textMesh != null) {
                    textMesh.enabled = phase % 2 != 0;
                }
            }

            yield return null;
        }
    }
}
