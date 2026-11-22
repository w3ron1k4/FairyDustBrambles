using UnityEngine;
using UnityEngine.InputSystem;

public class Counterattack : MonoBehaviour
{
    Collider2D col;
    private PlayerControl playerControl;
    public GameObject destroyEffectPrefab;
    private GameObject activeDestroyEffect;
    private int powerupPoints;
    private AudioSource attackAudio;
    public AudioClip audioDestroy;
    [SerializeField] private float effectDuration = 0.1f;

    void Start()
    {
        col = GetComponent<Collider2D>();
        playerControl = GameObject.Find("Player").GetComponent<PlayerControl>();
        attackAudio = GetComponent<AudioSource>();

    }

    void Update()
    {
        //destroy rhe enemy when clicked
        Vector2 clickPos = GetMouseClickPosition();
        if(clickPos != Vector2.zero && col.OverlapPoint(clickPos) && playerControl.powerup == true)
        {
            Debug.Log("Clicked at: " + clickPos);
            //play animation at this object location
            activeDestroyEffect = Instantiate(destroyEffectPrefab, transform.position + new Vector3(0, 0, 0), Quaternion.identity, transform);
            SoundFxPlayer.PlaySoundFx(attackAudio, audioDestroy, 0.5f);
            Destroy(gameObject, effectDuration);
            
            playerControl.powerup = false;

            Debug.Log("Has powerup? " + playerControl.powerup);
            //here destroy the powerup effect that is following the player from class player control
            playerControl.RemovePowerupEffect();
        }
    }

    Vector2 GetMouseClickPosition()
    {
        var pointer = Pointer.current; // mouse on desktop, finger on phone
        if (pointer != null && pointer.press.wasPressedThisFrame)
        {
            Vector2 pos = pointer.position.ReadValue();
            return Camera.main.ScreenToWorldPoint(new Vector3(pos.x, pos.y, 10f));
        }
        return Vector2.zero;
    }
}
