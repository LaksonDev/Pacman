using UnityEngine;

public class ScorePopupSpawner : MonoBehaviour {

    [SerializeField] private ScorePopup popupPrefab;

    private void Start() {
        ScoreManager.Instance.OnWorldScoreAwarded += ScoreManager_OnWorldScoreAwarded;
    }

    private void OnDestroy() {
        if (ScoreManager.Instance != null) {
            ScoreManager.Instance.OnWorldScoreAwarded -= ScoreManager_OnWorldScoreAwarded;
        }
    }

    private void ScoreManager_OnWorldScoreAwarded(object sender, ScoreManager.OnWorldScoreAwardedEventArgs e) {
        ScorePopup popup = Instantiate(popupPrefab, e.GetPosition(), Quaternion.identity);
        popup.Setup(e.GetPoints());
    }
}