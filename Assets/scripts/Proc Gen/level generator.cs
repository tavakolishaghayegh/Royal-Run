using System.Collections.Generic;
using UnityEngine;

public class levelgenerator : MonoBehaviour
{
    [SerializeField] cameracontroller cameracontroller;
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] int startingChunksAmount=12;
    [SerializeField] Transform chunkParent;
    [SerializeField] float chunkLength=10f;
    [SerializeField] float MoveSpeed=8f;
    [SerializeField] float minMoveSpeed=2f;
    List<GameObject> chunks=new List<GameObject>();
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
    MoveSpeed+=speedAmount;
    if(MoveSpeed < minMoveSpeed)
    {
      MoveSpeed=minMoveSpeed;
    }
    Physics.gravity=new Vector3(Physics.gravity.x,Physics.gravity.y,Physics.gravity.z- speedAmount);
    cameracontroller.ChangeCameraFOV(speedAmount);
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
    GameObject newChunk = Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);
    chunks.Add(newChunk);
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
