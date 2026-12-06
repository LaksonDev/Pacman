using UnityEngine;

[CreateAssetMenu(fileName = "ElroyTableSO", menuName = "Pacman/ElroyTableSO")]
public class ElroyTableSO : ScriptableObject {

    [SerializeField] private ElroyTier[] elroyTierArray;

    public ElroyTier GetTierFromLevel(int level) {
        bool found = false;
        ElroyTier best = default;

        foreach (ElroyTier elroyTier in elroyTierArray) {
            if (elroyTier.GetFromLevel() > level) continue;
            if (found && elroyTier.GetFromLevel() <= best.GetFromLevel()) continue;

            best = elroyTier;
            found = true;
        }
        
        return best;
    }
}