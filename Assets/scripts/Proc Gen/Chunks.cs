using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

public class Chunks : MonoBehaviour
{
    [SerializeField]GameObject FencePrefab;
    [SerializeField]GameObject ApplePrefab;
    [SerializeField]GameObject CoinPrefab;
   [SerializeField]float  appleSpawnChance=0.3f;
   [SerializeField]float  coinSpawnChance=0.5f;
   [SerializeField] float coinSeperationLength=2f;
    [SerializeField] float[] lanse ={-2.5f,0f,2.5f };
    levelgenerator levelgenerator;
    scoremanager scoremanager;
     List<int> availablelane= new List<int>{0,1,2};
    void Start()
    {
        SpawnFences();
        SpawnApple();
        SpawnCoins();
        
    }
    public void Init(levelgenerator levelgenerator, scoremanager scoremanager)
    {
        this.levelgenerator=levelgenerator;
        this.scoremanager=scoremanager;
        
    }

    void SpawnFences()
    {
       
        int fencesToSpawn=Random.Range(0,lanse.Length);


        for (int i = 0; i < fencesToSpawn; i++)
    {
      if (availablelane.Count <= 0) break;
      int selectedLane = SelectLane();
      Vector3 spawnPosition = new Vector3(lanse[selectedLane], transform.position.y, transform.position.z);
      Instantiate(FencePrefab, spawnPosition, Quaternion.identity, this.transform);

    }


  }

  

  void SpawnApple()
    {
        if(Random.value >appleSpawnChance|| availablelane.Count<=0)return;
       
        int selectedLane = SelectLane();
      Vector3 spawnPosition = new Vector3(lanse[selectedLane], transform.position.y, transform.position.z);
      Apple newApple= Instantiate(ApplePrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Apple>(); 
       newApple.Init(levelgenerator);
    }
     void SpawnCoins()
    {
        if(Random.value >coinSpawnChance|| availablelane.Count<=0)return;
       
        int selectedLane = SelectLane();
        int maxCoinsToSpawn=6;
        int coinsToSpawn =Random.Range(1,maxCoinsToSpawn);
        float topofChunkZPos=transform.position.z+ (coinSeperationLength * 2f);
        for (int i = 0; i < coinsToSpawn; i++)
        
        {
            float spawnPositionZ= topofChunkZPos-(i * coinSeperationLength);
             Vector3 spawnPosition = new Vector3(lanse[selectedLane], transform.position.y, spawnPositionZ);
            Coin newCoin= Instantiate(CoinPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Coin>();
            newCoin.Init(scoremanager);
            
        }
      
       
    }
  int SelectLane()
   {
        int randomLaneIndex = Random.Range(0, availablelane.Count);
        int selectedLane = availablelane[randomLaneIndex];
        availablelane.RemoveAt(randomLaneIndex);
        return selectedLane;
    }
        

}
