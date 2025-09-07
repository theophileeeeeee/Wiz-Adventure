using System;
using UnityEngine;
using UnityEngine.UI;

public class FlameBar : MonoBehaviour
{
    public Slider slider;
    public PlayerMovement playerMovement;
    public Gradient gradient;
    public Image fill;


    public void SetMaxFlame(float flame)
    {
        slider.maxValue = flame;
        slider.value = flame;
        fill.color = gradient.Evaluate(1f);
    }
    public void StartIncreasingFlame()
    {
        StartCoroutine(IncreaseFlameCoroutine());
        fill.color = gradient.Evaluate(slider.normalizedValue);
    }
    public void ResetBar()
    {
        slider.value = 0f;
        StartIncreasingFlame();
    }

    private System.Collections.IEnumerator IncreaseFlameCoroutine()
    {
        while (slider.value < 5f)
        {
            slider.value = Mathf.Min(slider.value + 0.1f, 5f);
            yield return new WaitForSeconds(0.1f);
            fill.color = gradient.Evaluate(slider.normalizedValue);
            playerMovement.CantFlame();
        }
        playerMovement.CanFlame();
    }

}
