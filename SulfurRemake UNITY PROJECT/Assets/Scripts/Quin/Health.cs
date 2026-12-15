using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IHealth
{
    [SerializeField] private float maxHealth = 100f;
    public UnityEvent<float> OnDamaged;
    public UnityEvent OnDeath;

    public float Current { get; private set; }
    public float Max => maxHealth;
    public bool IsDead { get; private set; }

    void Awake() => Current = maxHealth;

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;
        Current = Mathf.Max(0f, Current - amount);
        OnDamaged?.Invoke(amount);
        if (Current <= 0f) { IsDead = true; OnDeath?.Invoke(); }
    }

    public void Heal(float amount) =>
        Current = Mathf.Min(maxHealth, Current + amount);
}