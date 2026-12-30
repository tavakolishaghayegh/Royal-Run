using UnityEngine;

public class Apple : Pickup
{
   [SerializeField]float adjustChangeMoveSpeedAmount=3f;
  levelgenerator levelgenerator;
  public void Init(levelgenerator levelgenerator)
  {
    this.levelgenerator=levelgenerator;
  }
  protected override void onPickup()
  {
    levelgenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
  }
}
