using UnityEngine;

public class Window_Balai_Mecanic : MonoBehaviour
{
    public AudioClip soundOpen;

void Start()
{
   gameObject.SetActive(false);
}
    public void Open()
    {

        gameObject.SetActive(true);
        AudioManager.instance.PlayClipAt(soundOpen, transform.position);
    }

}