
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CameraController cameraController; 
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] GameObject checkpointPrefab; 
    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreManager scoreManager; 

    [Header("Level Settings")]
    [Tooltip("Do not change length value unless chunk prefab size reflects change")]
    [SerializeField] float chunkLength = 10f;
    [SerializeField] int startingChunksAmount = 12;
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float minMoveSpeed = 2f;
    [SerializeField] float maxMoveSpeed = 20f;
    [SerializeField] float minGravityZ = -22f;
    [SerializeField] float maxGravityZ = -2f;
    [SerializeField] int CheckpointSpawnStep = 8; 
    List<GameObject> chunks = new List<GameObject>();
    int chunkSpawnCounter = 0; 

    

    void Start()
    {
        SpawnStartingChunks();

    }

    void Update()
    {
        MoveChunks(); 
    }

    public void ChangeChunkMoveSpeed(float speedToAdd)
    {
        float newMoveSpeed = moveSpeed + speedToAdd;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);

        if (newMoveSpeed != moveSpeed)
        {
            moveSpeed = newMoveSpeed;
            float newGravityZ = Physics.gravity.z - speedToAdd;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ); 
            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);
            cameraController.ChangeCameraFOV(speedToAdd); 
        }

        
    } 

    private void SpawnStartingChunks()
    {
        for (int i = 0; i < startingChunksAmount; i++)
        {
            SpawnChunk();
        }
    }

    private void SpawnChunk()
    {
        float spawnPositionZ = CalculateSpawnPositionZ();
        GameObject chunkToSpawn;

        Vector3 chunkSpawnPosition = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);

        chunkToSpawn = ChooseChunkToSpawn();

        GameObject newChunkGO = Instantiate(chunkToSpawn, chunkSpawnPosition, quaternion.identity, chunkParent);
        

        chunks.Add(newChunkGO);
        Chunk newChunk = newChunkGO.GetComponent<Chunk>();
        newChunk.Init(this, scoreManager);
        chunkSpawnCounter++;
    }

    private GameObject ChooseChunkToSpawn()
    {
        GameObject chunkToSpawn;
        if (chunkSpawnCounter % CheckpointSpawnStep == 0 && chunkSpawnCounter != 0)
        {
            chunkToSpawn = checkpointPrefab;
            chunkSpawnCounter = 0;
        }
        else
        {
            chunkToSpawn = chunkPrefabs[UnityEngine.Random.Range(0, chunkPrefabs.Length)];
        }

        return chunkToSpawn;
    }

    private float CalculateSpawnPositionZ()
    {
        float spawnPositionZ;

        if (chunks.Count == 0)
        {
            spawnPositionZ = transform.position.z;
        }
        else
        {
            spawnPositionZ = chunks[chunks.Count - 1].transform.position.z + chunkLength;
        }

        return spawnPositionZ;
    }

    private void MoveChunks()
    {
        for(int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i]; 
            chunk.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));

            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                chunks.Remove(chunk);
                Destroy(chunk); 
                SpawnChunk(); 
            }
        }
    }

}
