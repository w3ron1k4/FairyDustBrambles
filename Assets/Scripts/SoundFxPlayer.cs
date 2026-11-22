using UnityEngine;

public class SoundFxPlayer : MonoBehaviour
{
    public static bool soundFxOn = true;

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
