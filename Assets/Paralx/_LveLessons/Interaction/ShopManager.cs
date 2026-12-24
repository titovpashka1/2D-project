using UnityEngine;
using TMPro;
using _LveLessons.Interaction.playER1; // Обязательно подключаем твой скрипт игрока

public class ShopManager : MonoBehaviour
{
    [SerializeField] private int healthPrice = 10;
    [SerializeField] private int speedPrice = 10;
    [SerializeField] private TextMeshProUGUI coinsText;

    [SerializeField] private Player player; // Ссылка на скрипт игрока на сцене

    private int _currentCoins;

    private void Start()
    {
        UpdateShopUI();
    }

    public void BuyHealthUpgrade()
    {
        _currentCoins = PlayerPrefs.GetInt("Coins", 0);

        if (_currentCoins >= healthPrice)
        {
            _currentCoins -= healthPrice;
            PlayerPrefs.SetInt("Coins", _currentCoins);

            int currentMaxHealth = PlayerPrefs.GetInt("MaxHealth", 3);
            PlayerPrefs.SetInt("MaxHealth", currentMaxHealth + 1);

            PlayerPrefs.Save();
            UpdateShopUI();

            Debug.Log("Покупка успішна! Здоров'я збільшено.");
        }
        else
        {
            Debug.Log("Недостатньо монет для покупки здоров'я!");
        }
    }

    public void BuySpeedUpgrade()
    {
        _currentCoins = PlayerPrefs.GetInt("Coins", 0);

        if (_currentCoins >= speedPrice)
        {
            _currentCoins -= speedPrice;
            PlayerPrefs.SetInt("Coins", _currentCoins);

            float currentSpeed = PlayerPrefs.GetFloat("PlayerSpeed", 5f);
            float newSpeed = currentSpeed + 1f; // Увеличиваем скорость на 1

            PlayerPrefs.SetFloat("PlayerSpeed", newSpeed);
            PlayerPrefs.Save();

            // Передаем новое значение напрямую в скрипт Player
            if (player != null)
            {
                player.SetSpeed(newSpeed);
            }
            else
            {
                Debug.LogWarning("Игрок не назначен в ShopManager!");
            }

            UpdateShopUI();

            Debug.Log("Покупка успішна! Швидкість збільшено.");
        }
        else
        {
            Debug.Log("Недостатньо монет для покупки швидкості!");
        }
    }

    private void UpdateShopUI()
    {
        _currentCoins = PlayerPrefs.GetInt("Coins", 0);
        coinsText.text = "Coins: " + _currentCoins.ToString();
    }
}