using UnityEngine;
using UnityEngine.SceneManagement;
public class Credits : MonoBehaviour
{
  public void LoadmainMenu()
    {
        
        FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
        StartCoroutine(waitFade());
    }
    private System.Collections.IEnumerator waitFade()
    {
        yield return new WaitForSeconds(1f);

       SceneManager.LoadScene("MainMenu");
    }
  private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
             SceneManager.LoadScene("MainMenu");
        }
    }
}
