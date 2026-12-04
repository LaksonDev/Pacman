using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ScoreManager : MonoBehaviour {

    public static ScoreManager Instance { get; private set; }

    public event EventHandler OnScoreChanged;

    public event EventHandler On10kPointsReached;
    public event EventHandler<OnWorldScoreAwardedEventArgs> OnWorldScoreAwarded;
    public sealed class OnWorldScoreAwardedEventArgs : EventArgs {
        private readonly int points;
        private readonly Vector3 position;

        public OnWorldScoreAwardedEventArgs(int points, Vector3 position) {
            this.points = points;
            this.position = position;
        }

        public int GetPoints() {
            return points;
        }

        public Vector3 GetPosition() {
            return position;
        }
    }

    [SerializeField] private GhostScoreSO ghostScoreSO;

    private int score;
    private int ghostsEatenThisPowerPellet;
    private bool isBonusGiven = false;

    private void Awake() {
        Instance = this;
    }

    private void OnEnable() {
        Pellet.OnAnyPelletEaten += Pellet_OnAnyPelletEaten;
        Pellet.OnAnyPowerPelletEaten += Pellet_OnAnyPowerPelletEaten;
        BaseGhost.OnAnyGhostEaten += BaseGhost_OnAnyGhostEaten;
        Fruit.OnAnyFruitEaten += Fruit_OnAnyFruitEaten;
    }

    private void OnDisable() {
        Pellet.OnAnyPelletEaten -= Pellet_OnAnyPelletEaten;
        Pellet.OnAnyPowerPelletEaten -= Pellet_OnAnyPowerPelletEaten;
        BaseGhost.OnAnyGhostEaten -= BaseGhost_OnAnyGhostEaten;
        Fruit.OnAnyFruitEaten -= Fruit_OnAnyFruitEaten;
    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }
    }

    public void ResetScore() {
        score = 0;
        isBonusGiven = false;
        OnScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Pellet_OnAnyPelletEaten(object sender, Pellet.OnAnyPelletEatenEventArgs e) {
        AddPoints(e.GetPelletSO().GetPoints());
    }

    private void Pellet_OnAnyPowerPelletEaten(object sender, EventArgs e) {
        ghostsEatenThisPowerPellet = 0;
    }

    private void BaseGhost_OnAnyGhostEaten(object sender, BaseGhost.OnAnyGhostEatenEventArgs e) {
        int points = ghostScoreSO.GetPointsForConsecutiveGhost(ghostsEatenThisPowerPellet);
        ghostsEatenThisPowerPellet++;

        AwardWorldScore(points, e.GetPosition());
    }

    private void Fruit_OnAnyFruitEaten(object sender, Fruit.OnAnyFruitEatenEventArgs e) {
        AwardWorldScore(e.GetFruitSO().GetPoints(), e.GetPosition());
    }

    private void AwardWorldScore(int points, Vector3 position) {
        if (points <= 0) return;

        AddPoints(points);
        OnWorldScoreAwarded?.Invoke(this, new OnWorldScoreAwardedEventArgs(points, position));
    }

    private void AddPoints(int points) {
        if (points <= 0) return;

        score += points;

        if (score >= 10_000 && !isBonusGiven) {
            isBonusGiven = true;
            On10kPointsReached?.Invoke(this, EventArgs.Empty);
        }
        
        OnScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetScore() {
        return score;
    }
}