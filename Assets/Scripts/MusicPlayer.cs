using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer instance;
    private AudioSource music;

    void Awake()
    {
        if( instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        music = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    public void MusicOff()
    {
        music.mute = true;
    }

    public void MusicOn()
    {
        music.mute = false;
    }
}
