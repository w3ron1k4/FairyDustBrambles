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
        SoundFxPlayer.PlaySoundFx(SoundFxPlayer.instance.soundFX, audioClick, 1.0f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGameMode()
    {
        SoundFxPlayer.PlaySoundFx(SoundFxPlayer.instance.soundFX, audioClick, 1.0f);
        SceneManager.LoadScene(0);
    }
}
