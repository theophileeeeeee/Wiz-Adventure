using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public AudioClip[] audioClips;
    public AudioSource audioSource;
    public static AudioManager instance;
    public AudioMixerGroup soundEffectsMixer;
    public AudioMixer audioMixer;

    public static float lastMusicVolume = -10f;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (audioMixer == null)
        {
            Debug.LogError("AudioMixer non assigné dans " + gameObject.name);
            return;
        }

        if (audioSource == null)
        {
            Debug.LogError("AudioSource non assigné dans " + gameObject.name);
            return;
        }

        if (audioClips == null || audioClips.Length == 0)
        {
            Debug.LogWarning("Aucun AudioClip assigné dans " + gameObject.name);
            return;
        }
        if (!PlayerPrefs.HasKey("MusicVolume"))
        {
            audioMixer.GetFloat("Music", out lastMusicVolume);
            PlayerPrefs.SetFloat("MusicVolume", lastMusicVolume);
        }
        else
        {
            lastMusicVolume = PlayerPrefs.GetFloat("MusicVolume");
        }

        audioSource.clip = audioClips[0];
        audioSource.Play();

        StartCoroutine(FadeInMusic());
    }

    void Update()
    {
        if (audioSource != null && !audioSource.isPlaying && audioClips.Length > 0)
        {
            ReplaySong();
        }

    }

    public void PlayNextSong()
    {
        if (audioClips == null || audioClips.Length == 0) return;

        int currentClipIndex = System.Array.IndexOf(audioClips, audioSource.clip);
        if (currentClipIndex == -1)
        {
            currentClipIndex = 0;
        }

        int nextClipIndex = (currentClipIndex + 1) % audioClips.Length;

        audioSource.clip = audioClips[nextClipIndex];
        audioSource.Play();
    }

    void ReplaySong()
    {
        if (audioSource.clip != null)
        {
            audioSource.Stop();
            audioSource.Play();
        }
    }

    public AudioSource PlayClipAt(AudioClip clip, Vector3 pos)
    {
        GameObject tempGO = new GameObject("TempAudio");
        tempGO.transform.position = pos;
        AudioSource tempAudioSource = tempGO.AddComponent<AudioSource>();
        tempAudioSource.clip = clip;
        tempAudioSource.outputAudioMixerGroup = soundEffectsMixer;
        tempAudioSource.Play();
        Destroy(tempGO, clip.length);
        return tempAudioSource;
    }

    public IEnumerator FadeInMusic()
    {
        float duration = 1f;
        float currentTime = 0f;
        float startVolume = -80f;
        float endVolume = lastMusicVolume;

        audioMixer.SetFloat("Music", startVolume);

        while (currentTime < duration)
        {
            currentTime += Time.unscaledDeltaTime;
            float newVolume = Mathf.Lerp(startVolume, endVolume, currentTime / duration);
            audioMixer.SetFloat("Music", newVolume);
            yield return null;
        }

        audioMixer.SetFloat("Music", endVolume);
        PlayerPrefs.SetFloat("MusicVolume", endVolume);
    }
    public void StopMusic(float fadeDuration = 1f)
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            StartCoroutine(FadeOutAndStop(fadeDuration));
        }
    }

    private IEnumerator FadeOutAndStop(float duration)
    {
        float currentTime = 0f;
        float startVolume;
        audioMixer.GetFloat("Music", out startVolume);

        float startLinear = Mathf.Pow(10f, startVolume / 20f);
        float targetLinear = Mathf.Pow(10f, -80f / 20f);

        while (currentTime < duration)
        {
            currentTime += Time.unscaledDeltaTime;
            float newLinear = Mathf.Lerp(startLinear, targetLinear, currentTime / duration);
            float newDb = Mathf.Log10(Mathf.Max(newLinear, 0.0001f)) * 20f;
            audioMixer.SetFloat("Music", newDb);
            yield return null;
        }

        audioMixer.SetFloat("Music", -80f);
        audioSource.Stop();
    }
}