using NUnit.Framework.Constraints;
using UnityEngine;

public class PickUpObjects : MonoBehaviour
{
    public AudioClip pickUpClip;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            AudioManager.instance.PlayClipAt(pickUpClip, transform.position);
            Inventory.instance.AddCoins(1);
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 1);
            PlayerPrefs.Save();
            CurrentSceneManager.instance.coinsPickedUpInThisSceneCount++;
            Destroy(gameObject);
        }
    }
}
