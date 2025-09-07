using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using System.Collections;

public class LoadSpecificScene : MonoBehaviour
{
    public string sceneName;
    public AudioMixer audioMixer;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadNextScene());
        }
    }

    public IEnumerator LoadNextScene()
    {
        if (FadeSystemManager.Instance != null && FadeSystemManager.Instance.fadeSystem != null)
        {
            LoadAndSaveData.instance.SaveData();
            FadeSystemManager.Instance.fadeSystem.SetTrigger("FadeIn");
            yield return StartCoroutine(FadeOutAudio());
            SceneManager.LoadScene(sceneName);
        }
    }

private IEnumerator FadeOutAudio()
{
    float duration = 1f;
    float currentTime = 0f;
    audioMixer.GetFloat("Music", out AudioManager.lastMusicVolume);

    float startVolume = AudioManager.lastMusicVolume;
    float targetVolume = -80f;

    while (currentTime < duration)
    {
        currentTime += Time.unscaledDeltaTime;
        float newVolume = Mathf.Lerp(startVolume, targetVolume, currentTime / duration);
        audioMixer.SetFloat("Music", newVolume);
        yield return null;
    }

    audioMixer.SetFloat("Music", targetVolume);
}

}
