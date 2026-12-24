using System.Collections;
using UnityEngine;

public class Obstaclespawner : MonoBehaviour
{
    [SerializeField] GameObject ObstaclePrefab; 
    [SerializeField] float obstacleSpawnTime=1f;
    int obstaclesSpawned=0;
    void Start()
    {
       StartCoroutine(SpawnobstacleRoutine());
        
        
    }
    IEnumerator SpawnobstacleRoutine(){
        while (obstaclesSpawned<5)
        {
            yield return new WaitForSeconds(obstacleSpawnTime);
            Instantiate(ObstaclePrefab,transform.position,Quaternion.identity);
            obstaclesSpawned++;
        }
        
        
    }

    
}
