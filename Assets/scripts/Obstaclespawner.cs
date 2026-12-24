using System.Collections;
using UnityEngine;

public class Obstaclespawner : MonoBehaviour
{
    [SerializeField] GameObject ObstaclePrefab; 
    [SerializeField] float obstacleSpawnTime=1f;
    
    void Start()
    {
       StartCoroutine(SpawnobstacleRoutine());
        
        
    }
    IEnumerator SpawnobstacleRoutine(){
        while (true)
        {
            yield return new WaitForSeconds(obstacleSpawnTime);
            Instantiate(ObstaclePrefab,transform.position,Random.rotation);
            
        }
        
        
    }

    
}
