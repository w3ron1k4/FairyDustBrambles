using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuUIHandler : MonoBehaviour
{
    private AudioSource controlAudio;
    public AudioClip audioClick;

    void Start()
    {
        controlAudio = GetComponent<AudioSource>();
    }
    
    public void changeScene()
    {
        StartCoroutine(WaitToChange());
    }

    public void OpenSettings()
    {
        StartCoroutine(WaitToOpen());
    }

    private IEnumerator WaitToOpen()
    {
        SoundFxPlayer.PlaySoundFx(controlAudio, audioClick, 1.0f);
        yield return new WaitForSeconds(audioClick.length);
        SceneManager.LoadScene(2);
    }

    private IEnumerator WaitToChange()
    {
        SoundFxPlayer.PlaySoundFx(controlAudio, audioClick, 1.0f);
        yield return new WaitForSeconds(audioClick.length);
        SceneManager.LoadScene(1);
    }
}
