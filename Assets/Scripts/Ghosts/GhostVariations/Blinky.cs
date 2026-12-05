using UnityEngine;

public class Blinky : BaseGhost {

    private enum ElroyStage {
        None,
        Elroy1,
        Elroy2
    }

    [SerializeField] private ElroyTableSO elroyTableSO;
    [SerializeField] private PelletCounter pelletCounter;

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

        int remainingPellets = pelletCounter.GetRemainingPelletCount();
        
        if (remainingPellets <= 0) return ElroyStage.None;

        if (remainingPellets <= elroyTier.GetElroy2PelletsLeft()) return ElroyStage.Elroy2;
        if (remainingPellets <= elroyTier.GetElroy1PelletsLeft()) return ElroyStage.Elroy1;

        return ElroyStage.None;
    }
}