
using System.Collections;
using UnityEngine;


public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] obstaclePrefabs;
    [SerializeField] float spawnDelay = 1f;
    [SerializeField] float minObstacleSpawnTime = .2f;
    [SerializeField] Transform obstacleParent;
    [SerializeField] float spawnWidth = 4f; 
     


    void Start()
    {

        StartCoroutine(SpawnObstacleRoutine());
    }

    public void DecreaseObstacleSpawnTime(float amount)
    {
        spawnDelay -= amount;

        if (spawnDelay <= minObstacleSpawnTime)
        {
            spawnDelay = minObstacleSpawnTime; 
        }
    }



    IEnumerator SpawnObstacleRoutine()
    {
        
        while (true)
        {
            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 spawnPosition = new Vector3(Random.Range(-spawnWidth, spawnWidth), transform.position.y, transform.position.z); 
            yield return new WaitForSeconds(spawnDelay); 
            Instantiate(obstaclePrefab, spawnPosition, Random.rotation, obstacleParent);
        }
        
    }

}
