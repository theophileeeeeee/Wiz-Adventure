using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class FirstStart : MonoBehaviour
{
    public TMP_InputField inputField1;
    public TMP_InputField inputField2;
    public GameObject ordre;
    public string levelToLoad;
    public void OnStartButtonClicked()
    {
        if (!string.IsNullOrEmpty(inputField1.text) && !string.IsNullOrEmpty(inputField2.text))
        {
           StartLevel01();
         
        }
        else
        {
            ordre.SetActive(true);
            StartCoroutine(DisableOrderMessage());
        }
    }
    private System.Collections.IEnumerator DisableOrderMessage()
    {
        yield return new WaitForSeconds(1f);
        ordre.SetActive(false);
    }
    public void StartLevel01()
    {
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");

        levelToLoad = "Level01";
        StartCoroutine(waitFade());
    }
    private System.Collections.IEnumerator waitFade()
    {
        yield return new WaitForSeconds(0.1f);
   PlayerPrefs.SetInt("InfosWindows", 1);
        SceneManager.LoadScene(levelToLoad);
    }
}