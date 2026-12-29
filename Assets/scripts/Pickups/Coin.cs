using UnityEngine;

public class Coin : Pickup
{
   [SerializeField] int scoreAmount=100;
    scoremanager scoremanager;

     void Start()
    {
        scoremanager=FindAnyObjectByType<scoremanager>();
        
    }
  protected override void onPickup()
  {
    scoremanager.IncreaseScore(scoreAmount);
  }
}
