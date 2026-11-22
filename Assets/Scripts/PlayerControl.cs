using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    private Rigidbody2D playerRb;
    private GameObject enemyRb;
    public GameObject powerupEffectPrefab;
    private GameObject activeEffect;
    public InputAction jumpAction;
    public InputAction shootAction;
    private AudioSource playerAudio;
    public AudioClip audioFly;
    public AudioClip audioCrash;
    public AudioClip audioSparkle;
    private bool playAudioOnce = true;
    [SerializeField] private Animator animator;
    [SerializeField] private Sprite[] characterSprites;
    [SerializeField] private RuntimeAnimatorController[] characterControllers;
    private float jumpForce = 15;
    public bool gameOver = false;
    public bool isMovingDown = false;
    public bool powerup = false;
    public int points = 0;
    private SpawnManager spawnManager;
    private MoveLeft moveLeft;
    private GameControl gameControl;
    private MoveUpDown moveUpDown;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
       
        int i = MainManager.Instance != null ? MainManager.Instance.selectedCharacterIndex : 0;
        if (characterControllers[i] != null)
        {
        animator.runtimeAnimatorController = characterControllers[i];
        }
        else
        {
        animator.enabled = false;
        GetComponent<SpriteRenderer>().sprite = characterSprites[i];
        }
        
        playerRb = GetComponent<Rigidbody2D>();
        spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        gameControl = GameObject.Find("GameControl").GetComponent<GameControl>();
        //moveUpDown = GameObject.Find("Toungue").GetComponent<MoveUpDown>();
        //moveLeft = GameObject.Find("Obstacle").GetComponent<MoveLeft>();
        jumpAction.Enable();
    }

    void Update()
    {
        if(jumpAction.triggered)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0);
            playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            //playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpForce);
            SoundFxPlayer.PlaySoundFx(playerAudio, audioFly, 0.3f);
            animator.SetTrigger("isFlyingUp");
        }

        if(isMovingDown)
        {
            transform.Translate(Vector3.down * Time.deltaTime * moveUpDown.speed);
            if(transform.position.y < -17)
            {
                transform.position = new Vector2(transform.position.x, -17);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("i was called");
        if(collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Obstacle"))
        {
            GetComponent<Rigidbody2D>().gravityScale = 6f;
            GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Powerup"))
        {
            powerup = true;
            Debug.Log("Has powerup? " + powerup);
            Destroy(collision.gameObject);
            //call for a function that spawns a powerup prefab at the location of the player
            //the function makes the prefab follow the players position So it should render every frame
            if(activeEffect == null)
            {
                SoundFxPlayer.PlaySoundFx(playerAudio, audioSparkle, 0.5f);
                activeEffect = Instantiate(powerupEffectPrefab, transform.position + new Vector3(0.5f, -1, 0), Quaternion.identity, transform);//what, where, rotation, PARENT
            }
        }
        if(collision.gameObject.CompareTag("AddPoint"))
        {
            points++;
            Debug.Log("+1 points, total points " + points);
            gameControl.UpdateScore(points);
        }

        if(collision.gameObject.CompareTag("Enemy"))
        {
            //make the character move down same as the enemy
            moveUpDown = collision.gameObject.GetComponentInChildren<MoveUpDown>();
            transform.position = new Vector2(collision.gameObject.transform.position.x, transform.position.y);
            isMovingDown = true;
            GameOver();
        }
    }

    public void RemovePowerupEffect()
    {
        if(activeEffect != null)
        {
            Destroy(activeEffect);
            activeEffect = null;
        }
    }

    private void GameOver()
    {
        Debug.Log("game over");
        if(playAudioOnce)
        {
            SoundFxPlayer.PlaySoundFx(playerAudio, audioCrash, 0.5f);
            playAudioOnce = false;
        }
        jumpAction.Disable();
        spawnManager.StopSpawning();
        MoveLeft.StopMoving();
        gameOver = true;
        gameControl.EndGame();

    }
}
