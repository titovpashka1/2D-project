using UnityEngine;
using TMPro;

public class UICoinCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    private int _totalCoins = 0;
    private int _highScore = 0;

    private void Start()
    {
        _totalCoins = PlayerPrefs.GetInt("Coins", 0);
        
        _highScore = PlayerPrefs.GetInt("HighScore", 0); 
        
        UpdateUI();
    }

    private void OnEnable() { Coin.OnCoinCollected += AddCoin; }
    private void OnDisable() { Coin.OnCoinCollected -= AddCoin; }

    private void AddCoin(int value)
    {
        _totalCoins += value;
        PlayerPrefs.SetInt("Coins", _totalCoins);

        if (_totalCoins > _highScore)
        {
            _highScore = _totalCoins;
            PlayerPrefs.SetInt("HighScore", _highScore);
        }

        PlayerPrefs.Save();
        UpdateUI();
    }

    private void UpdateUI()
    {
        coinText.text = "Coins: " + _totalCoins.ToString();
        highScoreText.text = "Score: " + _highScore.ToString();
    }
}