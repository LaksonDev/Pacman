using UnityEngine;

[CreateAssetMenu(fileName = "FruitSO", menuName = "Pacman/FruitSO")]
public class FruitSO : ScriptableObject {

    [SerializeField] private Sprite sprite;
    [SerializeField, Min(0)] private int points;

    public Sprite GetSprite() {
        return sprite;
    }

    public int GetPoints() {
        return points;
    }
}