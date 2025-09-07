using UnityEngine;

public class ButtonCloseInfos : MonoBehaviour
{
    public GameObject settingsWindow;
    public GameObject infosWindow;

    public void CloseTab()
    {
        settingsWindow.SetActive(false);
        infosWindow.SetActive(false);
        Time.timeScale = 1;
    }
    void Update()
    {
        if(PlayerPrefs.GetInt("InfosWindows") == 1)
        {
            infosWindow.SetActive(false);
        }
        else
        {
            infosWindow.SetActive(true);
        }
    }
}