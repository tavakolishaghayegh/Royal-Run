using UnityEngine;

public class Apple : Pickup
{
   [SerializeField]float adjustChangeMoveSpeedAmount=3f;
  levelgenerator levelgenerator;
  void Start()
  {
    levelgenerator=FindAnyObjectByType<levelgenerator>(); 
  }
  protected override void onPickup()
  {
    levelgenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
  }
}
