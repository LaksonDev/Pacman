using UnityEngine;

public class GhostScorePopupSpawner : MonoBehaviour {

    [SerializeField] private GhostScorePopup popupPrefab;

    private void Start() {
        ScoreManager.Instance.OnGhostScored += ScoreManager_OnGhostScored;
    }

    private void OnDestroy() {
        if (ScoreManager.Instance != null) {
            ScoreManager.Instance.OnGhostScored -= ScoreManager_OnGhostScored;
        }
    }

    private void ScoreManager_OnGhostScored(object sender, ScoreManager.OnGhostScoredEventArgs e) {
        GhostScorePopup popup = Instantiate(popupPrefab, e.GetPosition(), Quaternion.identity);
        popup.Setup(e.GetPoints());
    }
}