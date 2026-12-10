using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class ScorePopup : MonoBehaviour {

    private const int SORTING_ORDER = 20;

    [SerializeField, Min(0.1f)] private float lifetimeSeconds = 1f;
    [SerializeField] private float riseSpeed = 1.5f;

    private TextMeshPro textMesh;
    private float timeLeft;

    private void Awake() {
        textMesh = GetComponent<TextMeshPro>();

        GetComponent<MeshRenderer>().sortingOrder = SORTING_ORDER;
    }

    private void Update() {
        if (GameManager.Instance.IsGamePaused()) return;
        
        float deltaTime = Time.unscaledDeltaTime;

        transform.position += Vector3.up * (riseSpeed * deltaTime);

        timeLeft -= deltaTime;
        if (timeLeft <= 0f) {
            Destroy(gameObject);
        }
    }

    public void Setup(int points) {
        textMesh.text = points.ToString();
        timeLeft = lifetimeSeconds;
    }
}