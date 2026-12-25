using UnityEngine;

public class Chunks : MonoBehaviour
{
    [SerializeField]GameObject FencePrefab;
    [SerializeField] float[] lanse ={-2.5f,0f,2.5f };
    void Start()
    {
        SpawnFence();
        
    }

    void SpawnFence()
    {
        int randomLaneIndex=Random.Range(0,lanse.Length);
        Vector3 spawnPosition=new Vector3(lanse[randomLaneIndex],transform.position.y,transform.position.z);
        Instantiate(FencePrefab,spawnPosition,Quaternion.identity,this.transform);
        
    }

}
