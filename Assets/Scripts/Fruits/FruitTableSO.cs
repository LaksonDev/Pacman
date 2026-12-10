using System;
using UnityEngine;

[CreateAssetMenu(fileName = "FruitTableSO", menuName = "Pacman/FruitTableSO")]
public class FruitTableSO : ScriptableObject {

    [Serializable]
    public struct FruitEntry {
        [SerializeField, Min(1)] private int fromLevel;
        [SerializeField] private FruitSO fruitSO;

        public int GetFromLevel() {
            return fromLevel;
        }

        public FruitSO GetFruitSO() {
            return fruitSO;
        }
    }

    [SerializeField] private FruitEntry[] fruitEntryArray;

    public FruitSO GetFruitSOForLevel(int level) {
        FruitSO selected = null;
        int selectedFromLevel = int.MinValue;

        foreach (FruitEntry entry in fruitEntryArray) {
            int fromLevel = entry.GetFromLevel();

            if (fromLevel > level || fromLevel <= selectedFromLevel) continue;

            selectedFromLevel = fromLevel;
            selected = entry.GetFruitSO();
        }

        return selected;
    }
}