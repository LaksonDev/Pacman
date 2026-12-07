using UnityEngine;

[CreateAssetMenu(fileName = "AudioClipsRefsSO", menuName = "Pacman/AudioClipsRefsSO")]
public class AudioClipsRefsSO : ScriptableObject {

    [SerializeField] private AudioClip musicReady;
    [SerializeField] private AudioClip musicLevelComplete;

    [SerializeField] private AudioClip pelletWaka;
    [SerializeField] private AudioClip ghostEaten;
    [SerializeField] private AudioClip fruitEaten;
    [SerializeField] private AudioClip pacmanDeath;
    [SerializeField] private AudioClip extraLife;

    public AudioClip GetMusicReady() { return musicReady; }
    public AudioClip GetMusicLevelComplete() { return musicLevelComplete; }

    public AudioClip GetPelletWaka() { return pelletWaka; }
    public AudioClip GetGhostEaten() { return ghostEaten; }
    public AudioClip GetFruitEaten() { return fruitEaten; }
    public AudioClip GetPacmanDeath() { return pacmanDeath; }
    public AudioClip GetExtraLife() { return extraLife; }
}