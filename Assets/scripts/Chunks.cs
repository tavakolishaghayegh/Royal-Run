using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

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
        List<int> availablelane= new List<int>{0,1,2};
        int fencesToSpawn=Random.Range(0,lanse.Length);


        for (int i = 0; i < fencesToSpawn; i++)
        {
            if(availablelane.Count<=0)break;
            int randomLaneIndex=Random.Range(0,availablelane.Count);
            int selectedLane=availablelane[randomLaneIndex];
            availablelane.RemoveAt(randomLaneIndex);
            Vector3 spawnPosition=new Vector3(lanse[selectedLane],transform.position.y,transform.position.z);
            Instantiate(FencePrefab,spawnPosition,Quaternion.identity,this.transform);
            
        }
        
        
    }

}
