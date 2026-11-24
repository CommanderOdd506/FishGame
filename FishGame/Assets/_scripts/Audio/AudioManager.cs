using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource audioSource;

    public AudioEntry[] audioEntries;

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
    }


    public void PlayOneShot(int audioID)
    {
        AudioClip clip = GetClipByID(audioID);

        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }

    }

    private AudioClip GetClipByID(int clipID)
    {
        foreach (AudioEntry entry in audioEntries)
        {
            if (entry.audioID == clipID)
            {
                return entry.clip;
            }
        }
        return null;
    }
}

[Serializable]
public struct AudioEntry
{
    public int audioID;
    public string name;
    public AudioClip clip;
}