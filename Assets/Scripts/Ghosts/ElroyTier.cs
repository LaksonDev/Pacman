using System;
using UnityEngine;

[Serializable]
public struct ElroyTier {

    private const float PERCENT_DIVIDER = 100f;

    [SerializeField, Min(1)] private int fromLevel;

    [SerializeField, Min(0)] private int elroy1PelletsLeft;
    [SerializeField, Min(0f)] private float elroy1SpeedPercent;

    [SerializeField, Min(0)] private int elroy2PelletsLeft;
    [SerializeField, Min(0f)] private float elroy2SpeedPercent;

    public int GetFromLevel() {
        return fromLevel;
    }

    public int GetElroy1PelletsLeft() {
        return elroy1PelletsLeft;
    }

    public int GetElroy2PelletsLeft() {
        return elroy2PelletsLeft;
    }

    public float GetElroy1SpeedMultiplier() {
        return elroy1SpeedPercent / PERCENT_DIVIDER;
    }

    public float GetElroy2SpeedMultiplier() {
        return elroy2SpeedPercent / PERCENT_DIVIDER;
    }
}