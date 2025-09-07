using UnityEngine;

public class LevelAdd : MonoBehaviour
{
    public LevelSelector levelButtonsManager;
    public int levelToAdd = 1;
    void Start()
    {
        PlayerPrefs.SetInt("NiveauAtteint", levelToAdd);
        PlayerPrefs.Save();
    }

  
}
