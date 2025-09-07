using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUI : MonoBehaviour
{
    public GameObject pausePanel;
    public float time;
    public GameObject settingsPanel;
    void Start()
    {
        pausePanel.SetActive(false);
    }
    void Update()
    {
        time = Time.timeScale;
        if (Time.timeScale == 0)
        {
            pausePanel.SetActive(true);
        }
        else
        {
            StartCoroutine(DisablePausePanelAfterDelay());

        }

    }
    private System.Collections.IEnumerator DisablePausePanelAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        pausePanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
        StartCoroutine(waitFade());
    }
    private System.Collections.IEnumerator waitFade()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("MainMenu");
    }



    // Appelé par le bouton Respawn
    public void RespawnPlayer()
    {
        Time.timeScale = 1;
        Inventory.instance.RemoveCoins(CurrentSceneManager.instance.coinsPickedUpInThisSceneCount);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        PlayerHealth.instance.Respawn();
        pausePanel.SetActive(false);
    }
    public void activePausePanel()
    {
        pausePanel.SetActive(true);
    }
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }
}

