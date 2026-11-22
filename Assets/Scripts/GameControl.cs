using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameControl : MonoBehaviour
{
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI scoreText;
    public Button tryAgainButton;
    public Button exitButton;
    public bool gameOver;
    private AudioSource controlAudio;
    public AudioClip audioClick;

    void Start()
    {
        controlAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        
    }
    public void EndGame()
    {
        gameOverText.gameObject.SetActive(true);
        tryAgainButton.gameObject.SetActive(true);
        exitButton.gameObject.SetActive(true);

    }

    public void UpdateScore(int currentPoints)
    {
        scoreText.text = "Score: " + currentPoints;
    }

    public void RestartGame()
    {
        StartCoroutine(WaitToRestart());
    }

    public void ExitGameMode()
    {
        StartCoroutine(WaitToExit());
    }

    private IEnumerator WaitToRestart()
    {
        SoundFxPlayer.PlaySoundFx(controlAudio, audioClick, 1.0f);
        yield return new WaitForSeconds(audioClick.length);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator WaitToExit()
    {
        SoundFxPlayer.PlaySoundFx(controlAudio, audioClick, 1.0f);
        yield return new WaitForSeconds(audioClick.length);
        SceneManager.LoadScene(0);
    }
}
