using System.Collections;
using UnityEngine;

public class Obstaclespawner : MonoBehaviour
{
    [SerializeField] GameObject[] ObstaclePrefabs; 
    [SerializeField] float obstacleSpawnTime=1f;
    [SerializeField] Transform obstacleParent;
   [SerializeField] float spawnWidth=4f;
    
    void Start()
    {
       StartCoroutine(SpawnobstacleRoutine());
        
        
    }
    IEnumerator SpawnobstacleRoutine(){
        while (true)
        {
            GameObject ObstaclePrefab= ObstaclePrefabs[Random.Range(0,ObstaclePrefabs.Length)];
            Vector3 spawnPosition= new Vector3(Random.Range(-spawnWidth,spawnWidth),transform.position.y,transform.position.z);
            yield return new WaitForSeconds(obstacleSpawnTime);
            Instantiate(ObstaclePrefab,spawnPosition,Random.rotation,obstacleParent);
            
        }
        
        
    }

    
}
