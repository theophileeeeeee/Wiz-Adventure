using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;

public class LevelSelector : MonoBehaviour
{
    public Button[] levelButtons;
    public int levelReached;
    public AudioClip validSound;
    public GameObject InfosUI;
    public Text titrePartieText;
    public TMP_InputField pseudoInput;

    private void Start()
    {
        if (PlayerPrefs.HasKey("pseudo"))
        {
            pseudoInput.text = PlayerPrefs.GetString("pseudo");
        }
        UpdateTitrePartie();
    }

    void Update()
    {
        UpdateTitrePartie();
        levelReached = PlayerPrefs.GetInt("levelReached");
        for (int i = 1; i < levelButtons.Length; i++)
        {
            if (i + 1 > levelReached)
            {
                levelButtons[i].interactable = false;
            }
        }
    }

    public void LoadLevelPassed(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }

  public void UpdateTitrePartie()
{
    string pseudo = pseudoInput.text;
    int niveauAffiche = (levelReached == 0) ? 1 : levelReached;
    titrePartieText.text = "-Partie de : " + pseudo + " - " + "\n" + "Niveau atteint : " + niveauAffiche;
    PlayerPrefs.SetString("pseudo", pseudo);
}

    public void DeletePrefs()
    {
        InfosUI.SetActive(true);
        PlayerPrefs.DeleteAll();
        pseudoInput.text = "";
        Debug.Log("PlayerPrefs reset!");
    }
}