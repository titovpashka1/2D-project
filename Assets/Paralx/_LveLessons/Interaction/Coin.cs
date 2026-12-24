using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Coin : MonoBehaviour
{
    [SerializeField] private float jumpForceMin = 4f;
    [SerializeField] private float jumpForceMax = 7f;
    [SerializeField] private float sideForce = 2f;
    [SerializeField] private int coinValue = 1;

    private Rigidbody2D _rb;

    public static event Action<int> OnCoinCollected;

    
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        float randomJump = Random.Range(jumpForceMin, jumpForceMax);
        float randomDir = Random.Range(-sideForce, sideForce);
        
        Vector2 popDirection = new Vector2(randomDir, randomJump);

        _rb.AddForce(popDirection, ForceMode2D.Impulse);

        int s = 3;
        //save
        PlayerPrefs.SetInt("Wallet", s);
        
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnCoinCollected?.Invoke(coinValue);
            Destroy(gameObject);
        }
        
        //load
        int s = PlayerPrefs.GetInt("Wallet",4);


    }
}
