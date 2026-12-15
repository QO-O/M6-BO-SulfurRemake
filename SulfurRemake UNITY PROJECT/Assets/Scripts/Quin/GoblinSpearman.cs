using UnityEngine;

public class GoblinSpearman : GoblinEntity, IHealth
{
    protected override void Attack(Transform player)
    {
        // Placeholder: thrust. Later: brief wind-up, then damage along a forward ray.
        {
            if (player.TryGetComponent(out IHealth target))
                target.TakeDamage(Damage);
        }
    }
}
