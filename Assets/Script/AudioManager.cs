using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public float minPitch = 0.8f;
    public float maxPitch = 1.2f;

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    public List<Sound> sounds;
    private Dictionary<string, Sound> soundDictionary;
    private AudioSource sfxSource;
    private AudioSource loopSource;
    private AudioSource musicSource;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        loopSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();

        loopSource.loop = true;
        musicSource.loop = true;

        soundDictionary = new Dictionary<string, Sound>();

        foreach (Sound sound in sounds)
        {
            if (!soundDictionary.ContainsKey(sound.name))
            {
                soundDictionary.Add(sound.name, sound);
            }
        }
    }
    public void PlayMusic(string soundName)
    {
        if (soundDictionary.ContainsKey(soundName))
        {
            Sound sound = soundDictionary[soundName];

            // If the requested track is already assigned, ensure it's actually playing.
            // (E.g. GameOver stops music, then we "re-play" the same track on Retry/Menu.)
            if (musicSource.clip == sound.clip)
            {
                musicSource.volume = sound.volume;
                if (!musicSource.isPlaying)
                    musicSource.Play();
                return;
            }

            musicSource.clip = sound.clip;
            musicSource.volume = sound.volume;
            musicSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioManager: Music track " + soundName + " not found!");
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
    public void PlaySoundSFX(string soundName)
    {
        if (soundDictionary.ContainsKey(soundName))
        {
            sfxSource.pitch = Random.Range(minPitch, maxPitch);
            sfxSource.PlayOneShot(soundDictionary[soundName].clip, soundDictionary[soundName].volume);
        }
        else
        {
            Debug.LogWarning("AudioManager: Sound " + soundName + " not found!");
        }
    }
    public void PlaySoundSFXWithoutPitch(string soundName)
    {
        if (soundDictionary.ContainsKey(soundName))
        {
            sfxSource.PlayOneShot(soundDictionary[soundName].clip, soundDictionary[soundName].volume);
        }
        else
        {
            Debug.LogWarning("AudioManager: Sound " + soundName + " not found!");
        }
    }
    public void PlayLoopingSound(string soundName)
    {
        if (soundDictionary.ContainsKey(soundName))
        {
            loopSource.clip = soundDictionary[soundName].clip;
            loopSource.volume = soundDictionary[soundName].volume;
            if (!loopSource.isPlaying)
            {
                loopSource.Play();
            }
        }
        else
        {
            Debug.LogWarning("AudioManager: Sound " + soundName + " not found!");
        }
    }

    public void StopLoopingSound()
    {
        if (loopSource.isPlaying)
        {
            loopSource.Stop();
        }
    }
}
