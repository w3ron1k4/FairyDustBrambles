using UnityEngine;

public class SoundFxPlayer : MonoBehaviour
{

    public static SoundFxPlayer instance;
    public AudioSource soundFX;
    public static bool soundFxOn;

    void Awake()
    {
        soundFxOn = true;

        if( instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        soundFX = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    public static void PlaySoundFx(AudioSource source, AudioClip clip, float volume = 1f)
    {
        if (soundFxOn)
        {
            source.PlayOneShot(clip, volume);
        }
    }

    public static void SetSoundOn()
    {
        soundFxOn = true;
    }
    public static void SetSoundOff()
    {
        soundFxOn = false;
    }
}
