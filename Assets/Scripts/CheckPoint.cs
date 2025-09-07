using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private Transform playerSpawn;
    public AudioClip checksound;

    private void Awake()
    {
        playerSpawn = GameObject.FindWithTag("PlayerSpawn").transform;
        if (playerSpawn == null)
        {
            Debug.LogError("PlayerSpawn not found!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player entered checkpoint.");
            playerSpawn.position = transform.position;
            AudioManager.instance.PlayClipAt(checksound, transform.position);
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
            Debug.Log("Checkpoint activated and collider disabled.");
        }
    }
}
