using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] float timeToAdd = 5f;
    [SerializeField] float obstacleDecreaseSpawnDelay = .2f; 

    GameManager gameManager;
    ObstacleSpawner obstacleSpawner;
    const string playerTag = "Player";

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        obstacleSpawner = FindFirstObjectByType<ObstacleSpawner>(); 
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            gameManager.IncreaseTime(timeToAdd);
            obstacleSpawner.DecreaseObstacleSpawnTime(obstacleDecreaseSpawnDelay); 
        }
    }

}
