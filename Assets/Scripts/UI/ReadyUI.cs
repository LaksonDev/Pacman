using System;
using TMPro;
using UnityEngine;

public class ReadyUI : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI readyTextMesh;

    private void Awake() {
        readyTextMesh.enabled = false;
    }

    private void OnEnable() {
        LevelManager.Instance.OnLevelLoaded += LevelManager_OnLevelLoaded;
        RoundStartController.OnRoundStarted += RoundStartController_OnRoundStarted;
    }

    private void OnDisable() {
        if (LevelManager.Instance != null) {
            LevelManager.Instance.OnLevelLoaded -= LevelManager_OnLevelLoaded;
        }

        RoundStartController.OnRoundStarted -= RoundStartController_OnRoundStarted;
    }

    private void LevelManager_OnLevelLoaded(object sender, LevelManager.OnLevelLoadedEventArgs e) {
        readyTextMesh.enabled = true;
    }

    private void RoundStartController_OnRoundStarted(object sender, EventArgs e) {
        readyTextMesh.enabled = false;
    }
}