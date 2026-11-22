using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SettingsUIHandler : MonoBehaviour
{
    private AudioSource settingsAudio;
    public AudioClip audioClick;

    void Start()
    {
        settingsAudio = GetComponent<AudioSource>();
    }

    public void SelectCharacter(int characterIndex)
    {
        SoundFxPlayer.PlaySoundFx(settingsAudio, audioClick, 1.0f);
        MainManager.Instance.selectedCharacterIndex = characterIndex;
    }

    public void BackToMenu()
    {
        StartCoroutine(WaitToExit());
    }

    private IEnumerator WaitToExit()
    {
        SoundFxPlayer.PlaySoundFx(settingsAudio, audioClick, 1.0f);
        yield return new WaitForSeconds(audioClick.length);
        SceneManager.LoadScene(0);
    }

    public void MusicOff()
    {
        MusicPlayer.instance.MusicOff();
    }

    public void MusicOn()
    {
        MusicPlayer.instance.MusicOn();
    }

    public void SoundOff()
    {
        SoundFxPlayer.SetSoundOff();
    }

    public void SoundOn()
    {
        SoundFxPlayer.SetSoundOn();
    }
}
