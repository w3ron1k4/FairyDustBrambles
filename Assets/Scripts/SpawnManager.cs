using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject obstaclePrefab2;
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;
    public GameObject addPointPrefab;
    public static float repeatDelay = 3;
    private float timeSinceLastSpawn = 3f;
    public bool isSpawning = true;

    void Start()
    {
        isSpawning = true;
    }

    void Update()
    {
        if(!isSpawning) return;

        timeSinceLastSpawn += Time.deltaTime;
        if(timeSinceLastSpawn >= repeatDelay)
        {
            SpawnObstacle();
            timeSinceLastSpawn = 0;
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    void SpawnObstacle()
    {
        int randomSpawnY = Random.Range(-17, -7);
        Vector3 spawnPos = new Vector3(25, randomSpawnY, 0);
        int gap = Random.Range(27,30);
        Vector3 spawnPos2 = new Vector3(25, randomSpawnY + gap, 0);
        Vector3 spawnPos3 = new Vector3(25, 0, 0);
        
        Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
        Instantiate(obstaclePrefab2, spawnPos2, obstaclePrefab2.transform.rotation);
        Instantiate(addPointPrefab, spawnPos3, addPointPrefab.transform.rotation);

        int enemyGap = Random.Range(30,40);
        Vector3 enemyPos = new Vector3(enemyGap, -12.5f, 0);
        int ifSpawnEnemy = Random.Range(1,10);
        if(ifSpawnEnemy > 5)
        {
            Instantiate(enemyPrefab, enemyPos, enemyPrefab.transform.rotation);
        }

        int powerupGap = Random.Range(15,25);
        int powerupY = Random.Range(10, -10);
        Vector3 powerupPos = new Vector3(powerupGap, powerupY, 0);
        //make spawn rarely
        //if(ifSpawnEnemy > 2)
        //{
            Instantiate(powerupPrefab, powerupPos, powerupPrefab.transform.rotation);
        //}

        MoveLeft.speed+= 0.1f;
        repeatDelay = 24f / MoveLeft.speed;
        Debug.Log(MoveLeft.speed);
    }
}
