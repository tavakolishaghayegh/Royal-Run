using UnityEngine;

public class Apple : Pickup
{
  protected override void onPickup()
  {
    Debug.Log("power up");
  }
}
