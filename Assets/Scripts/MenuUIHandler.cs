using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuUIHandler : MonoBehaviour
{
    public AudioClip audioClick;

    public void changeScene()
    {
        SoundFxPlayer.PlaySoundFx(SoundFxPlayer.instance.soundFX, audioClick, 1.0f);
        SceneManager.LoadScene(1);
    }

    public void OpenSettings()
    {
        SoundFxPlayer.PlaySoundFx(SoundFxPlayer.instance.soundFX, audioClick, 1.0f);
        SceneManager.LoadScene(2);
    }
}
