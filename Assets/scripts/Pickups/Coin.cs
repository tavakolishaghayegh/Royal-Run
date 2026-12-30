using UnityEngine;

public class Coin : Pickup
{
   [SerializeField] int scoreAmount=100;
    scoremanager scoremanager;

     public void Init(scoremanager scoremanager)
    {
       this.scoremanager=scoremanager;
        
    }
  protected override void onPickup()
  {
    scoremanager.IncreaseScore(scoreAmount);
  }
}
