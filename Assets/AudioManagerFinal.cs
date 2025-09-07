using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class AudioManagerFinal : MonoBehaviour
{
    public AudioClip[] audioClips;
    public AudioSource audioSource;
    public static AudioManagerFinal instance;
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
            PlayNextSong();
        }
    }

    void PlayNextSong()
    {
        int currentClipIndex = System.Array.IndexOf(audioClips, audioSource.clip);
        int nextClipIndex = (currentClipIndex + 1) % audioClips.Length;
        audioSource.clip = audioClips[nextClipIndex];
        audioSource.Play();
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
}
