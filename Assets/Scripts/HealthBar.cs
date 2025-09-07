using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public int flammeUnlockValue;
    public GameObject FlammeBar;
    public Gradient gradient;
    public Image fill;
    public GameObject flameindic;
    public GameObject flyindic;
    public int flameunlockvalue;
    public int balaivalue;

    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
        slider.value = health;

        fill.color = gradient.Evaluate(1f);
    }

    public void SetHealth(int health)
    {
        slider.value = health;

        fill.color = gradient.Evaluate(slider.normalizedValue);
    }
    void Update()
    {
       flameunlockvalue = PlayerPrefs.GetInt("FlameUnlocked", 0);
       balaivalue = PlayerPrefs.GetInt("BalaiUnlocked", 0);

        if (PlayerPrefs.GetInt("FlameUnlocked", 0) == 0)
        {
            if (flameindic != null)
            {
                flameindic.SetActive(false);
            }
            if (FlammeBar != null)
            {
                FlammeBar.SetActive(false);
            }

        }
        else
        {
            if (flameindic != null)
            {
                flameindic.SetActive(true);
            }
            if (FlammeBar != null)
            {
                FlammeBar.SetActive(true);
            }
        }
        if (PlayerPrefs.GetInt("BalaiUnlocked", 0) == 0)
        {
            if (flyindic != null)
            {
                flyindic.SetActive(false);
            }
        }
        else
        {
            if (flyindic != null)
            {
                flyindic.SetActive(true);
            }
        }
    }
}
