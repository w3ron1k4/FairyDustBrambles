using UnityEngine;

public class MoveUpDown : MonoBehaviour
{
    private float maxHeight = 3;
    private float height = 3 + 15;
    private float initialDistance = 10;
    private bool movingUp = false;
    public float speed;
    private MoveLeft moveLeft;

    void Start()
    {
        moveLeft = GetComponentInParent<MoveLeft>();
        float distance = transform.position.x - initialDistance;
        speed = (height * MoveLeft.speed) / initialDistance;
    }

    private bool hasTriggered = false;

    void Update()
    {
        if(transform.position.x < initialDistance && !hasTriggered)
        {
            hasTriggered = true;
            movingUp = true;
        }
    
        if(hasTriggered && movingUp && transform.position.y < maxHeight)
        {
            transform.Translate(Vector3.up * Time.deltaTime * speed);
        }
        else if(hasTriggered)
        {
            movingUp = false;
            transform.Translate(Vector3.down * Time.deltaTime * speed);
        }
        //destroy if too far down
    }
}
