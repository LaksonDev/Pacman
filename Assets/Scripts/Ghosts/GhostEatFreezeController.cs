using UnityEngine;

public class GhostEatFreezeController : MonoBehaviour {

    private float freezeDurationSeconds = .5f;
    private bool isFreezing;
    private float freezeTimeLeft;

    private void OnEnable() {
        BaseGhost.OnAnyGhostEaten += BaseGhost_OnAnyGhostEaten;
    }

    private void OnDisable() {
        BaseGhost.OnAnyGhostEaten -= BaseGhost_OnAnyGhostEaten;

        EndFreeze();
    }

    private void Update() {
        if (!isFreezing) return;

        freezeTimeLeft -= Time.unscaledDeltaTime;

        if (freezeTimeLeft <= 0f) {
            EndFreeze();
        }
    }

    private void BaseGhost_OnAnyGhostEaten(object sender, BaseGhost.OnAnyGhostEatenEventArgs e) {
        freezeTimeLeft = freezeDurationSeconds;

        if (isFreezing) return;

        isFreezing = true;
        Time.timeScale = 0f;
    }

    private void EndFreeze() {
        if (!isFreezing) return;

        isFreezing = false;
        Time.timeScale = 1f;
    }
}