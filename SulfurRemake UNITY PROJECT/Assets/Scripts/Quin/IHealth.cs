using UnityEngine;

public interface IHealth
{
    bool IsDead { get; }
    void TakeDamage(float amount);
}
