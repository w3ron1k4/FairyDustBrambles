using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public static float speed = 8.0f;
    private static bool move = true;
   
    void Start()
    {
        move = true;
    }

    void Update()
    {
        if(move)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
            if(transform.position.x < -15)
            {
                Destroy(gameObject);

            }
        }
    }

    public static void StopMoving()
    {
        move = false;
        speed = 8.0f;
    }
}
