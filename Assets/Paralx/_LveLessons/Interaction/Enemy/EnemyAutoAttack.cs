using UnityEngine;

public class EnemyAutoAttack : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackCooldown = 1.5f;

    private AttackTargetFinder _finder;
    private Health _health;
    private EnemyAnimation _enemyAnimation;
    private float _nextAttackTime;

    private void Awake()
    {
        _finder = GetComponent<AttackTargetFinder>();
        _health = GetComponent<Health>();
        _enemyAnimation = GetComponent<EnemyAnimation>();
    }

    private void Update()
    {
        if (!_health.IsAlive())
            return;

        if (Time.time < _nextAttackTime)
            return;

        var target = _finder.FindTarget();

        if (target == null)
            return;

        _enemyAnimation.PlayAttack();
        target.Interact(damage);

        _nextAttackTime = Time.time + attackCooldown;
    }
}
