using UnityEngine;

public class playercollisionhandler : MonoBehaviour
{
  void OnCollisionEnter(Collision other)
  {
    Debug.Log(other.gameObject.name);
    
  }
}
