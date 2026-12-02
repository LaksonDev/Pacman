using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class Fruit : MonoBehaviour, IEdible {

    public static event EventHandler<OnAnyFruitEatenEventArgs> OnAnyFruitEaten;
    public sealed class OnAnyFruitEatenEventArgs : EventArgs {
        private readonly FruitSO fruitSO;
        private readonly Vector3 position;

        public OnAnyFruitEatenEventArgs(FruitSO fruitSO, Vector3 position) {
            this.fruitSO = fruitSO;
            this.position = position;
        }

        public FruitSO GetFruitSO() {
            return fruitSO;
        }

        public Vector3 GetPosition() {
            return position;
        }
    }

    private SpriteRenderer spriteRenderer;
    private FruitSO fruitSO;
    private bool isEaten;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticData() {
        OnAnyFruitEaten = null;
    }

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Setup(FruitSO fruitSO) {
        this.fruitSO = fruitSO;
        spriteRenderer.sprite = fruitSO.GetSprite();
    }

    public void Eat() {
        if (isEaten) return;
        isEaten = true;

        Vector3 eatenPosition = transform.position;

        Destroy(gameObject);
        OnAnyFruitEaten?.Invoke(this, new OnAnyFruitEatenEventArgs(fruitSO, eatenPosition));
    }
}