using Pathfinding;
using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] private float destroyDelay = 2f;
    [SerializeField] private GameObject coinPrefab;
    
    
    private Health _health;
    private AIPath _aiPath;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _aiPath = GetComponent<AIPath>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        _health.OnDie += Die;
    }

    private void OnDisable()
    {
        _health.OnDie -= Die;
    }
    
    [ContextMenu("Die")]
    public void Die()
    {
        _aiPath.enabled = false;
        _rb.linearVelocity = Vector2.zero;
        _rb.gravityScale = 1f;


        for (int i = 0; i < 5; i++)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }

        
        Destroy(gameObject, destroyDelay);
    }
}
