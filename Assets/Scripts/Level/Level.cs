using UnityEngine;

public class Level : MonoBehaviour {

    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform[] ghostSpawnPointArray;
    [SerializeField] private Transform ghostHouseExitPoint;
    [SerializeField] private Transform fruitSpawnPoint;
    [SerializeField] private Rect[] tunnelAreaArray;

    public Vector2 GetGhostHouseExitPosition() {return ghostHouseExitPoint.position; }
    public Vector2 GetPlayerSpawnPosition() {return playerSpawnPoint.position; }
    public int GetGhostSpawnPointCount() {return ghostSpawnPointArray.Length; }
    public Vector2 GetGhostSpawnPosition(int index) {return ghostSpawnPointArray[index].position;}
    public Vector2 GetFruitSpawnPosition() {return fruitSpawnPoint.position;}

    public bool IsInTunnel(Vector2 position) {
        foreach (Rect area in tunnelAreaArray) {
            if (area.Contains(position)) return true;
        }

        return false;
    }
}