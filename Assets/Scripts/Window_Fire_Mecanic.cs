using UnityEngine;

public class Window_Fire_Mecanic : MonoBehaviour
{
    public AudioClip openSound;

    void Start()
    {
        gameObject.SetActive(false);
    }
    public void Open()
    {
    AudioManager.instance.PlayClipAt(openSound, transform.position);
        gameObject.SetActive(true);
    }

}