using UnityEngine;

public class GoblinYoung : GoblinEntity, IHealth
{
    // Ankle biter: quick, short-range lunge + bite
    protected override void Attack(Transform player)
    {
        // Placeholder: instant damage. Later: play bite anim, apply damage at the "bite frame".
        if (player.TryGetComponent(out IHealth target))
                target.TakeDamage(Damage);
    }
}