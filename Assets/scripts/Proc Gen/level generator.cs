using System.Collections.Generic;
using UnityEngine;

public class levelgenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] cameracontroller cameracontroller;
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] GameObject checkpointChunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] scoremanager scoremanager;
    [Header("Level Settings")]
    [Tooltip("The amount of chunks we start with")]
    [SerializeField] int startingChunksAmount=12;
    [SerializeField] int checkpointChunkInterval=8;
    [Tooltip("Do not change chunk length value unless chunk prefab size reflects change")]
    [SerializeField] float chunkLength=10f;
    [SerializeField] float MoveSpeed=8f;
    [SerializeField] float minMoveSpeed=2f;
    [SerializeField] float maxMoveSpeed=20f;
    [SerializeField] float minGravityz=-22f;
    [SerializeField] float maxGravityz=-2f;
    List<GameObject> chunks=new List<GameObject>();
    int chunksSpawned=0;
    void Start()
  {
    SpawnStartingChunks();

  }
  void Update()
  {
    moveChunks();
  }
  public void ChangeChunkMoveSpeed(float speedAmount)
  {
    float newMoveSpeed=MoveSpeed+speedAmount;
    newMoveSpeed=Mathf.Clamp(newMoveSpeed,minMoveSpeed,maxMoveSpeed);
    
    if(newMoveSpeed !=MoveSpeed)
    {
      MoveSpeed=newMoveSpeed;
      float newGravityz=Physics.gravity.z-speedAmount;
      newGravityz=Mathf.Clamp(newGravityz,minGravityz,maxGravityz);
      Physics.gravity=new Vector3(Physics.gravity.x,Physics.gravity.y,newGravityz);
      
      cameracontroller.ChangeCameraFOV(speedAmount);
    }
    
    
  }

  void SpawnStartingChunks()
  {
    for (int i = 0; i < startingChunksAmount; i++)
    {
      SpawnChunk();
    }
  }

  private void SpawnChunk()
  {
    float spawnPositionZ = CalculateSpawnPostionZ();

    Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);

    GameObject chunkToSpawn = ChooseChunkToSpawn();

    GameObject newChunkGo = Instantiate(chunkToSpawn, chunkSpawnPos, Quaternion.identity, chunkParent);
    chunks.Add(newChunkGo);
    Chunks newChunk = newChunkGo.GetComponent<Chunks>();
    newChunk.Init(this, scoremanager);
    chunksSpawned++;

  }

  private GameObject ChooseChunkToSpawn()
  {
    GameObject chunkToSpawn;
    if (chunksSpawned % checkpointChunkInterval == 0 && chunksSpawned!=0)
    {
      chunkToSpawn = checkpointChunkPrefab;
    }
    else
    {
      chunkToSpawn = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
    }

    return chunkToSpawn;
  }

  float CalculateSpawnPostionZ()
  {
    float spawnPositionZ;
    if (chunks.Count == 0)
    {
      spawnPositionZ = transform.position.z;

    }
    else
    {
      spawnPositionZ=chunks[chunks.Count-1].transform.position.z+chunkLength;

    }

    return spawnPositionZ;
  }
  void moveChunks()
    {
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk=chunks[i];
            chunk.transform.Translate(-transform.forward * (MoveSpeed * Time.deltaTime));
            if (chunk.transform.position.z<= Camera.main.transform.position.z - chunkLength)
            {
              chunks.Remove(chunk);
                Destroy(chunk);
                SpawnChunk();
            }
        }
        
    }
}
