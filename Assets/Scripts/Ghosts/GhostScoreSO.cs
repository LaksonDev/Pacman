using UnityEngine;

[CreateAssetMenu(fileName = "GhostScoreSO", menuName = "Pacman/GhostScoreSO")]
public class GhostScoreSO : ScriptableObject {
    
    [SerializeField] private int[] pointsPerConsecutiveGhostArray = { 200, 400, 800, 1600 };
    
    public int GetPointsForConsecutiveGhost(int consecutiveIndex) {
        if (pointsPerConsecutiveGhostArray.Length == 0) return 0;

        int clampedIndex = Mathf.Min(consecutiveIndex, pointsPerConsecutiveGhostArray.Length - 1);
        return pointsPerConsecutiveGhostArray[clampedIndex];
    }
}
