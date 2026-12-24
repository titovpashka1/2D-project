using UnityEngine;

public class PlayerAttackInput : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private AttackTargetFinder _finder;
    private Health _health;
    private Animator _animator;

    private void Awake()
    {
        _finder = GetComponent<AttackTargetFinder>();
        _health = GetComponent<Health>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!_health.IsAlive())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        _animator.SetTrigger("Attack");

        var target = _finder.FindTarget();

        if (target != null)
        {
            target.Interact(damage);
        }
    }
}
