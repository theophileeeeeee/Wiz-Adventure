using UnityEngine;
using UnityEngine.UI;

public class CoinBarMeca : MonoBehaviour
{
    public Slider coinSlider;
    public int maxCoins = 600;
    public int coins;

    void Start()
    {
        if (coinSlider == null)
        {
            Debug.LogError("Aucun Slider assigné à CoinBarMeca !");
            return;
        }
        coinSlider.maxValue = maxCoins;
        UpdateCoinBar();
    }

    void Update()
    {
        UpdateCoinBar();
    }

    void UpdateCoinBar()
    {

        coins = PlayerPrefs.GetInt("Coins", 0);
        coinSlider.value = Mathf.Clamp(coins, 0, maxCoins);
    }
}