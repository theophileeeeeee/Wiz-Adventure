using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioClip validSound;
    public string levelToLoad;
    public string levelToLoad02;
    public GameObject settingsWindow;
    public GameObject SelectLevel;
    public GameObject EnterInfos;
    public GameObject progressionWindows;
    public void Start()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeOut");
    }
    public void StartGame()
    {
       
       SelectLevel.SetActive(true);
       AudioManager.instance.PlayClipAt(validSound,transform.position);
       if (PlayerPrefs.GetInt("InfosWindows", 0) == 0)
        {
            EnterInfos.SetActive(true);
        }
        else
        {
            EnterInfos.SetActive(false);
        }
    }
    public void StartLevel01()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
        levelToLoad = "Level01";
        StartCoroutine(waitFade());
    }
    public void StartLevel02()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
        levelToLoad = "Level02";
        StartCoroutine(waitFade());
    }
    public void StartLevel03()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
        levelToLoad = "Level03";
        StartCoroutine(waitFade());
    }
    public void StartLevel04()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
        levelToLoad = "Level03(suite)";
        StartCoroutine(waitFade());
    }
    public void StartLevel05()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
        levelToLoad = "Level04";
        StartCoroutine(waitFade());
    }
    private System.Collections.IEnumerator waitFade()
    {
        AudioManager.instance.PlayClipAt(validSound, transform.position);
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(levelToLoad);
    }

    public void Credits()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
       levelToLoad = "Credits";
        StartCoroutine(waitFade());
    }
    public void Progression()
    {
        progressionWindows.SetActive(true);
        AudioManager.instance.PlayClipAt(validSound,transform.position);
    }
    public void XPHideButton()
{
    int currentCoins = PlayerPrefs.GetInt("Coins", 0);
    PlayerPrefs.SetInt("Coins", currentCoins + 500);
    PlayerPrefs.Save();
}
    public void PlayBonusLevel()
   {
       levelToLoad = "LevelBonus";
       StartCoroutine(waitFade());
   }

    public void Settings()
    {
        settingsWindow.SetActive(true);
        AudioManager.instance.PlayClipAt(validSound,transform.position);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}