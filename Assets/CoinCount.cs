using UnityEngine;
using UnityEngine.UI;

public class CoinCount : MonoBehaviour
{
    public Text coinText;
    public Text palier100Text;
    public Text palier250Text;
    public Text palier500Text;
    public Button palier500Button;

    private bool armebonusrecue = false;
    private bool arme500recue = false;

    void Start()
    {
        armebonusrecue = PlayerPrefs.GetInt("ArmeBonusRecue", 0) == 1;
        arme500recue = PlayerPrefs.GetInt("Arme500Recue", 0) == 1;
    }

    public void ActivatePalier350()
    {
        armebonusrecue = true;
        PlayerPrefs.SetInt("ArmeBonusRecue", 1);
        PlayerPrefs.Save();
    }

    public void ActivatePalier500()
    {
        arme500recue = true;
        PlayerPrefs.SetInt("Arme500Recue", 1);
        PlayerPrefs.Save();
    }

    void Update()
    {
        int coins = PlayerPrefs.GetInt("Coins", 0);
        coinText.text = coins.ToString();

        palier100Text.color = coins >= 100 ? Color.green : Color.white;
        palier250Text.color = coins >= 250 ? Color.green : Color.white;
        palier500Text.color = coins >= 500 ? Color.green : Color.white;

        palier500Button.interactable = coins >= 500;
        if (arme500recue)
        {
            ColorBlock cb = palier500Button.colors;
            cb.normalColor = Color.green;
            cb.highlightedColor = Color.green;
            cb.pressedColor = Color.green;
            cb.selectedColor = Color.green;
            cb.disabledColor = Color.green;
            palier500Button.colors = cb;
        }
    }
}