using System;
using UnityEngine;

public class Blinky : BaseGhost {

    private enum ElroyStage {
        None,
        Elroy1,
        Elroy2
    }

    [SerializeField] private ElroyTableSO elroyTableSO;
    [SerializeField] private PelletCounter pelletCounter;
    [SerializeField] private GhostHouseReleaser ghostHouseReleaser;

    private bool isElroySuspended;
    
    private void Start() {
        LevelManager.Instance.OnLevelLoaded += LevelManager_OnLevelLoaded;
        ghostHouseReleaser.OnAllGhostsReleased += GhostHouseReleaser_OnAllGhostsReleased;
    }

    private void OnDestroy() {
        if (LevelManager.Instance != null) {
            LevelManager.Instance.OnLevelLoaded -= LevelManager_OnLevelLoaded;
        }

        if (ghostHouseReleaser != null) {
            ghostHouseReleaser.OnAllGhostsReleased -= GhostHouseReleaser_OnAllGhostsReleased;
        }
    }

    private void LevelManager_OnLevelLoaded(object sender, LevelManager.OnLevelLoadedEventArgs e) {
        isElroySuspended = e.IsRoundRestart();
    }

    private void GhostHouseReleaser_OnAllGhostsReleased(object sender, EventArgs e) {
        isElroySuspended = false;
    }

    protected override Vector2 GetChaseTarget() {
        return GetPlayerCell();
    }

    protected override float GetNormalSpeedMultiplier(LevelTier tier) {
        ElroyStage stage = GetElroyStage(out ElroyTier elroyTier);

        if (stage == ElroyStage.Elroy2) return elroyTier.GetElroy2SpeedMultiplier();
        if (stage == ElroyStage.Elroy1) return elroyTier.GetElroy1SpeedMultiplier();

        return base.GetNormalSpeedMultiplier(tier);
    }

    protected override bool ShouldIgnoreScatter() {
        return GetElroyStage(out _) != ElroyStage.None;
    }

    private ElroyStage GetElroyStage(out ElroyTier elroyTier) {
        elroyTier = elroyTableSO.GetTierFromLevel(GameManager.Instance.GetCurrentLevel());

        if (isElroySuspended) return ElroyStage.None;

        int remainingPellets = pelletCounter.GetRemainingPelletCount();

        if (remainingPellets <= 0) return ElroyStage.None;

        if (remainingPellets <= elroyTier.GetElroy2PelletsLeft()) return ElroyStage.Elroy2;
        if (remainingPellets <= elroyTier.GetElroy1PelletsLeft()) return ElroyStage.Elroy1;

        return ElroyStage.None;
    }
}