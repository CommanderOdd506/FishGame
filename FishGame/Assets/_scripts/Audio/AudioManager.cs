using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource audioSource;

    public AudioEntry[] audioEntries;

    [Header("Music")]
    public AudioClip defaultMusic;
    public AudioMixerGroup musicMixerGroup;    // your Music group, so the settings slider still works
    [Range(0f, 1f)] public float musicVolume = 1f;
    public bool playDefaultMusicOnStart = true;

    // Two sources so one can fade out while the other fades in
    private AudioSource musicSourceA;
    private AudioSource musicSourceB;
    private AudioSource activeMusicSource;
    private AudioClip targetMusicClip;
    private Coroutine musicFadeRoutine;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance);
            instance = this;
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        musicSourceA = CreateMusicSource();
        musicSourceB = CreateMusicSource();
        activeMusicSource = musicSourceA;
    }

    void Start()
    {
        if (playDefaultMusicOnStart && defaultMusic != null)
        {
            PlayMusic(defaultMusic, 0f);
        }
    }


    public void PlayOneShot(int audioID)
    {
        AudioEntry entry = GetEntryByID(audioID);

        if (entry != null && entry.clip != null)
        {
            audioSource.PlayOneShot(entry.clip, entry.volume);
        }
    }

    private AudioEntry GetEntryByID(int audioID)
    {
        foreach (AudioEntry entry in audioEntries)
        {
            if (entry.audioID == audioID)
            {
                return entry;
            }
        }
        return null;
    }

    // ---------- Music ----------

    // Crossfades from whatever is playing to this clip. Does nothing if it's already the current track.
    public void PlayMusic(AudioClip clip, float fadeTime = 1f)
    {
        if (clip == null) return;
        if (clip == targetMusicClip) return;
        targetMusicClip = clip;

        AudioSource fadingOut = activeMusicSource;
        AudioSource fadingIn = activeMusicSource == musicSourceA ? musicSourceB : musicSourceA;

        // If we were just fading away from this same clip (e.g. left and re-entered the casino quickly),
        // keep it playing from where it is instead of restarting it
        bool alreadyPlayingThisClip = fadingIn.clip == clip && fadingIn.isPlaying;
        if (!alreadyPlayingThisClip)
        {
            fadingIn.clip = clip;
            fadingIn.Play();
        }

        activeMusicSource = fadingIn;

        // Stop a fade that's still running so volumes don't get stuck halfway
        if (musicFadeRoutine != null) StopCoroutine(musicFadeRoutine);
        musicFadeRoutine = StartCoroutine(CrossfadeMusic(fadingOut, fadingIn, fadeTime));
    }

    public void ReturnToDefaultMusic(float fadeTime = 1f)
    {
        PlayMusic(defaultMusic, fadeTime);
    }

    // Fades all music to silence (e.g. before the boss fight plays its own music)
    public void StopMusic(float fadeTime = 1f)
    {
        targetMusicClip = null;

        if (musicFadeRoutine != null) StopCoroutine(musicFadeRoutine);
        musicFadeRoutine = StartCoroutine(FadeOutAllMusic(fadeTime));
    }

    private IEnumerator FadeOutAllMusic(float fadeTime)
    {
        float startVolumeA = musicSourceA.volume;
        float startVolumeB = musicSourceB.volume;
        float timer = 0f;

        while (timer < fadeTime)
        {
            timer += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(timer / fadeTime);

            musicSourceA.volume = Mathf.Lerp(startVolumeA, 0f, progress);
            musicSourceB.volume = Mathf.Lerp(startVolumeB, 0f, progress);
            yield return null;
        }

        musicSourceA.volume = 0f;
        musicSourceB.volume = 0f;
        musicSourceA.Stop();
        musicSourceB.Stop();
        musicFadeRoutine = null;
    }

    private IEnumerator CrossfadeMusic(AudioSource fadingOut, AudioSource fadingIn, float fadeTime)
    {
        float fadingOutStartVolume = fadingOut.volume;
        float fadingInStartVolume = fadingIn.volume;
        float timer = 0f;

        while (timer < fadeTime)
        {
            // Unscaled so it still fades if a menu pauses time
            timer += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(timer / fadeTime);

            fadingOut.volume = Mathf.Lerp(fadingOutStartVolume, 0f, progress);
            fadingIn.volume = Mathf.Lerp(fadingInStartVolume, musicVolume, progress);
            yield return null;
        }

        fadingOut.volume = 0f;
        fadingOut.Stop();
        fadingIn.volume = musicVolume;
        musicFadeRoutine = null;
    }

    private AudioSource CreateMusicSource()
    {
        AudioSource musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0f;
        musicSource.outputAudioMixerGroup = musicMixerGroup;
        return musicSource;
    }
}

[Serializable]
public class AudioEntry
{
    public int audioID;
    public string name;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}