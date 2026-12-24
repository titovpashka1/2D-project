using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    private Animator _animator;
    private Health _health;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.OnDamaged += PlayHit;
        _health.OnDie += PlayDeath;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= PlayHit;
        _health.OnDie -= PlayDeath;
    }

    public void PlayAttack()
    {
        _animator.SetTrigger("Attack");
    }

    private void PlayHit()
    {
        _animator.SetTrigger("Hit");
    }

    private void PlayDeath()
    {
        _animator.SetTrigger("Death");
    }
}
