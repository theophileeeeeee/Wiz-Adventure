using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public AudioClip doorCloseSound;
    public AudioClip doorOpenSound;
    void Start()
    {

    }
    public void OpenDoor()
    {
        gameObject.SetActive(false);
        Debug.Log("Door opened");
        AudioManager.instance.PlayClipAt(doorOpenSound, transform.position);

    }
    public void CloseDoor()
    {
        gameObject.SetActive(true);
        Debug.Log("Door closed");
        AudioManager.instance.PlayClipAt(doorCloseSound, transform.position);
    }

   
}
