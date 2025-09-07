using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class DeclenchFight : MonoBehaviour
{
    public CameraFolllow cameraFollowObject;
    public GameObject Door;
    public FinalBoss bossIA;
    public GameObject BossBar;
    public GameObject CellulGround;
    private BoxCollider2D triggerCollider;

    void Start()
    {
        triggerCollider = GetComponent<BoxCollider2D>();

        if (bossIA != null)
            bossIA.enabled = false;
        
        if (CellulGround != null)
            CellulGround.SetActive(true);

        if (BossBar != null)
            BossBar.SetActive(false);

        if (Door != null)
            Door.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.instance.PlayNextSong();

            if (Door != null)
                Door.SetActive(true);

            if (cameraFollowObject != null)
                cameraFollowObject.BossMode();

            if (BossBar != null)
                BossBar.SetActive(true);

            if (bossIA != null)
                bossIA.enabled = true;

        
            if (triggerCollider != null)
                triggerCollider.enabled = false;
        }
    }

    public void StopFight()
    {
        if (BossBar != null)
            BossBar.SetActive(false);

        if (cameraFollowObject != null)
            cameraFollowObject.PlayerMode();

        StartCoroutine(WaitAndDeactivateCellulGround());
    }

    private IEnumerator WaitAndDeactivateCellulGround()
    {
        yield return new WaitForSeconds(1f);
        if (CellulGround != null)
            CellulGround.SetActive(false);
        AudioManager.instance.StopMusic(5f);

    }

    public void GOTOCREDITS()
    {
        SceneManager.LoadScene("Credits");
    }
}
