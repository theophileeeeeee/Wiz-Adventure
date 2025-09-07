using UnityEngine;

public class ValidNewParty : MonoBehaviour
{
    public AudioClip validSound;
    public GameObject fenetre;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fenetre.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OpenWindow()
    {
        fenetre.SetActive(true);
    }
    public void CloseWindow()
    {
        AudioManager.instance.PlayClipAt(validSound, transform.position);
        fenetre.SetActive(false);
    }
}
