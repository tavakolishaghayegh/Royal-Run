using UnityEngine;

public class Coin : Pickup
{
  protected override void onPickup()
  {
    Debug.Log("Add points");
  }
}
