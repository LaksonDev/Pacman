using System;
using System.Collections;
using UnityEngine;

public class SoundManager : MonoBehaviour {

    public static SoundManager Instance { get; private set; }

    [SerializeField] private AudioClipsRefsSO audioClipsRefsSO;
    
    private float sfxVolume = 1f;
    private float musicVolume = 0.5f;
    private float pelletSoundSeconds = 0.1f;
    private bool isMuted;
    private AudioSource sfxSource;
    private AudioSource pelletSource;
    private AudioSource musicSource;

    private WaitForSeconds pelletSoundWait;
    private Coroutine pelletSoundRoutine;

    private void Awake() {
        Instance = this;

        sfxSource = CreateAudioSource(sfxVolume);
        pelletSource = CreateAudioSource(sfxVolume);
        musicSource = CreateAudioSource(musicVolume);

        pelletSoundWait = new WaitForSeconds(pelletSoundSeconds);
    }

    private void Start() {
        if (PlayerInput.Instance != null) {
            PlayerInput.Instance.OnMutePressed += PlayerInput_OnMutePressed;
        }

        GameManager.Instance.OnPauseChanged += GameManager_OnPauseChanged;
        LevelManager.Instance.OnLevelLoaded += LevelManager_OnLevelLoaded;
        LevelManager.Instance.OnLevelCompleted += LevelManager_OnLevelCompleted;
        RoundStartController.OnRoundStarted += RoundStartController_OnRoundStarted;

        Pellet.OnAnyPelletEaten += Pellet_OnAnyPelletEaten;
        Fruit.OnAnyFruitEaten += Fruit_OnAnyFruitEaten;
        BaseGhost.OnAnyGhostEaten += BaseGhost_OnAnyGhostEaten;
        BaseGhost.OnAnyGhostCaughtPlayer += BaseGhost_OnAnyGhostCaughtPlayer;

        ScoreManager.Instance.On10kPointsReached += ScoreManager_On10kPointsReached;
        
        if (LevelManager.Instance.GetCurentLevel() != null) {
            PlayReadyMusic();
        }
    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }

        if (GameManager.Instance != null) {
            GameManager.Instance.OnPauseChanged -= GameManager_OnPauseChanged;
        }

        if (PlayerInput.Instance != null) {
            PlayerInput.Instance.OnMutePressed -= PlayerInput_OnMutePressed;
        }

        RoundStartController.OnRoundStarted -= RoundStartController_OnRoundStarted;
        Pellet.OnAnyPelletEaten -= Pellet_OnAnyPelletEaten;
        Fruit.OnAnyFruitEaten -= Fruit_OnAnyFruitEaten;
        BaseGhost.OnAnyGhostEaten -= BaseGhost_OnAnyGhostEaten;
        BaseGhost.OnAnyGhostCaughtPlayer -= BaseGhost_OnAnyGhostCaughtPlayer;

        if (LevelManager.Instance != null) {
            LevelManager.Instance.OnLevelLoaded -= LevelManager_OnLevelLoaded;
            LevelManager.Instance.OnLevelCompleted -= LevelManager_OnLevelCompleted;
        }

        if (ScoreManager.Instance != null) {
            ScoreManager.Instance.On10kPointsReached -= ScoreManager_On10kPointsReached;
        }
    }

    private void GameManager_OnPauseChanged(object sender, GameManager.OnPauseChangedEventArgs e) {
        SetAudioPaused(e.IsPaused());
    }

    private void PlayerInput_OnMutePressed(object sender, EventArgs e) {
        isMuted = !isMuted;
        sfxSource.mute = isMuted;
        pelletSource.mute = isMuted;
        musicSource.mute = isMuted;
    }

    private void SetAudioPaused(bool isPaused) {
        AudioSource[] audioSources = { sfxSource, pelletSource, musicSource };

        foreach (AudioSource audioSource in audioSources) {
            if (isPaused) {
                audioSource.Pause();
            } else {
                audioSource.UnPause();
            }
        }
    }

    private bool IsGamePaused() {
        return GameManager.Instance != null && GameManager.Instance.IsGamePaused();
    }
    
    private void LevelManager_OnLevelLoaded(object sender, LevelManager.OnLevelLoadedEventArgs e) {
        PlayReadyMusic();
    }

    private void LevelManager_OnLevelCompleted(object sender, LevelManager.OnLevelCompletedEventArgs e) {
        PlayMusic(audioClipsRefsSO.GetMusicLevelComplete(), false);
    }

    private void RoundStartController_OnRoundStarted(object sender, EventArgs e) {
        StopMusic();
    }
    
    private void Pellet_OnAnyPelletEaten(object sender, Pellet.OnAnyPelletEatenEventArgs e) {
        PlayPelletSfx(audioClipsRefsSO.GetPelletWaka());
    }

    private void Fruit_OnAnyFruitEaten(object sender, Fruit.OnAnyFruitEatenEventArgs e) {
        PlaySfx(audioClipsRefsSO.GetFruitEaten());
    }

    private void BaseGhost_OnAnyGhostEaten(object sender, BaseGhost.OnAnyGhostEatenEventArgs e) {
        PlaySfx(audioClipsRefsSO.GetGhostEaten());
    }
    
    private void BaseGhost_OnAnyGhostCaughtPlayer(object sender, EventArgs e) {
        StopMusic();
        PlaySfx(audioClipsRefsSO.GetPacmanDeath());
    }

    private void ScoreManager_On10kPointsReached(object sender, EventArgs e) {
        PlaySfx(audioClipsRefsSO.GetExtraLife());
    }

    private void PlayReadyMusic() {
        PlayMusic(audioClipsRefsSO.GetMusicReady(), false);
    }

    private void PlaySfx(AudioClip clip) {
        if (clip == null || IsGamePaused()) return;

        sfxSource.PlayOneShot(clip);
    }

    private void PlayPelletSfx(AudioClip clip) {
        if (clip == null || IsGamePaused()) return;

        pelletSource.clip = clip;
        pelletSource.Play();

        if (pelletSoundRoutine != null) {
            StopCoroutine(pelletSoundRoutine);
        }

        pelletSoundRoutine = StartCoroutine(PelletSoundRoutine());
    }

    private IEnumerator PelletSoundRoutine() {
        yield return pelletSoundWait;

        pelletSource.Stop();
        pelletSoundRoutine = null;
    }

    private void PlayMusic(AudioClip clip, bool loop) {
        if (clip == null) {
            musicSource.Stop();
            return;
        }

        if (IsGamePaused()) return;

        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    private void StopMusic() {
        musicSource.Stop();
    }

    private AudioSource CreateAudioSource(float volume) {
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = volume;
        return audioSource;
    }
}