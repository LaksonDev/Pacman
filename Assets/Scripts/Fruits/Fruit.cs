using UnityEngine;
using System;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class Fruit : MonoBehaviour, IEdible {

    public static event EventHandler<OnAnyFruitEatenEventArgs> OnAnyFruitEaten;
    public sealed class OnAnyFruitEatenEventArgs : EventArgs {
        private readonly FruitSO fruitSO;

        public OnAnyFruitEatenEventArgs(FruitSO fruitSO) {
            this.fruitSO = fruitSO;
        }

        public FruitSO GetFruitSO() {
            return fruitSO;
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
        
        Destroy(gameObject);
        OnAnyFruitEaten?.Invoke(this, new OnAnyFruitEatenEventArgs(fruitSO));
    }
}
