using UnityEngine;

public class levelgenerator : MonoBehaviour
{
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] int startingChunksAmount=12;
    [SerializeField] Transform chunkParent;
    [SerializeField] float chunkLength=10f;
    [SerializeField] float MoveSpeed=8f;
    GameObject[] chunks=new GameObject[12];
    void Start()
  {
    SpawnChunks();

  }
  void Update()
  {
    moveChunks();
  }

  void SpawnChunks()
  {
    for (int i = 0; i < startingChunksAmount; i++)
    {
      float spawnPositionZ = CalculateSpawnPostionZ(i);
      Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);
      GameObject newChunk= Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);
      chunks[i]=newChunk;
    }
  }

   float CalculateSpawnPostionZ(int i)
  {
    float spawnPositionZ;
    if (i == 0)
    {
      spawnPositionZ = transform.position.z;

    }
    else
    {
      spawnPositionZ = transform.position.z + (i * chunkLength);

    }

    return spawnPositionZ;
  }
  void moveChunks()
    {
        for (int i = 0; i < chunks.Length; i++)
        {
            chunks[i].transform.Translate(-transform.forward * (MoveSpeed * Time.deltaTime));
            
        }
        
    }
}
