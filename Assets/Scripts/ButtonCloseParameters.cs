using UnityEngine;

public class ButtonCloseParameters : MonoBehaviour
{
    public GameObject settingsWindow;
    public AudioClip invalidSound;
    public void CloseTab()
    {
        settingsWindow.SetActive(false);
        AudioManager.instance.PlayClipAt(invalidSound,transform.position);
    }
}