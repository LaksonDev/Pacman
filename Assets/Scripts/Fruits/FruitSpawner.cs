using UnityEngine;

public class FruitSpawner : MonoBehaviour {

    [SerializeField] private FruitTableSO fruitTableSO;
    [SerializeField] private Fruit fruitPrefab;

    private int[] spawnThresholdArray = { 70, 170 };
    private Vector2 lifetimeRangeSeconds = new Vector2(9f, 10f);

    private Level currentLevel;
    private int pelletsEatenThisLevel;
    private int nextThresholdIndex;
    private Fruit activeFruit;
    private float fruitTimeLeft;

    private void OnEnable() {
        LevelManager.Instance.OnLevelLoaded += LevelManager_OnLevelLoaded;
        LevelManager.Instance.OnLevelCompleted += LevelManager_OnLevelCompleted;
        Pellet.OnAnyPelletEaten += Pellet_OnAnyPelletEaten;
        Fruit.OnAnyFruitEaten += Fruit_OnAnyFruitEaten;
    }

    private void OnDisable() {
        if (LevelManager.Instance != null) {
            LevelManager.Instance.OnLevelLoaded -= LevelManager_OnLevelLoaded;
            LevelManager.Instance.OnLevelCompleted -= LevelManager_OnLevelCompleted;
        }

        Pellet.OnAnyPelletEaten -= Pellet_OnAnyPelletEaten;
        Fruit.OnAnyFruitEaten -= Fruit_OnAnyFruitEaten;
    }

    private void Update() {
        if (activeFruit == null) return;

        fruitTimeLeft -= Time.deltaTime;

        if (fruitTimeLeft <= 0f) {
            DespawnFruit();
        }
    }

    private void LevelManager_OnLevelLoaded(object sender, LevelManager.OnLevelLoadedEventArgs e) {
        if (e.GetLevel() != currentLevel) {
            currentLevel = e.GetLevel();
            pelletsEatenThisLevel = 0;
            nextThresholdIndex = 0;
        }

        DespawnFruit();
    }

    private void LevelManager_OnLevelCompleted(object sender, LevelManager.OnLevelCompletedEventArgs e) {
        DespawnFruit();
    }

    private void Pellet_OnAnyPelletEaten(object sender, Pellet.OnAnyPelletEatenEventArgs e) {
        pelletsEatenThisLevel++;

        if (nextThresholdIndex >= spawnThresholdArray.Length) return;
        if (pelletsEatenThisLevel < spawnThresholdArray[nextThresholdIndex]) return;

        nextThresholdIndex++;
        SpawnFruit();
    }

    private void SpawnFruit() {
        DespawnFruit();

        FruitSO fruitSO = fruitTableSO.GetFruitSOForLevel(GameManager.Instance.GetCurrentLevel());
        if (fruitSO == null) return;

        Vector2 spawnPosition = currentLevel.GetFruitSpawnPosition();
        activeFruit = Instantiate(fruitPrefab, spawnPosition, Quaternion.identity, currentLevel.transform);
        activeFruit.Setup(fruitSO);

        fruitTimeLeft = Random.Range(lifetimeRangeSeconds.x, lifetimeRangeSeconds.y);
    }

    private void Fruit_OnAnyFruitEaten(object sender, Fruit.OnAnyFruitEatenEventArgs e) {
        if ((Fruit)sender == activeFruit) {
            activeFruit = null;
        }
    }

    private void DespawnFruit() {
        if (activeFruit != null) {
            Destroy(activeFruit.gameObject);
        }

        activeFruit = null;
    }
}