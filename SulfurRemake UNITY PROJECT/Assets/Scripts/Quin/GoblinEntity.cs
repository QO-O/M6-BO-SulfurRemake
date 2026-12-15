using UnityEngine;

[RequireComponent(typeof(Health))]
public abstract class GoblinEntity : MonoBehaviour
{
    [SerializeField] private float damage = 15f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;

    public float Damage => damage;
    public float AttackRange => attackRange;
    public bool IsDead => health.IsDead;
    public Health HealthComponent => health;

    protected EnemyHoning Honing { get; private set; }
    private Health health;
    private float lastAttackTime = -999f;

    protected virtual void Awake()
    {
        health = GetComponent<Health>();
        Honing = GetComponent<EnemyHoning>();
        health.OnDeath.AddListener(HandleDeath);
    }

    void OnDestroy() { if (health != null) health.OnDeath.RemoveListener(HandleDeath); }

    public void TakeDamage(float amount) => health.TakeDamage(amount);

    private void HandleDeath()
    {
        if (Honing != null) Honing.enabled = false;
        transform.Rotate(90f, 0f, 0f);
    }

    public void TryAttack(Transform player)
    {
        if (IsDead || player == null) return;
        if (Time.time - lastAttackTime < attackCooldown) return;
        if (Vector3.Distance(transform.position, player.position) > attackRange) return;

        lastAttackTime = Time.time;
        Attack(player);
    }

    protected abstract void Attack(Transform player);
}
