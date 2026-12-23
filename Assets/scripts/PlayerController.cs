using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float movespped=5f;
    Vector2 movement;
    Rigidbody rigidbody;

     void Awake() {
        rigidbody=GetComponent<Rigidbody>();
        
    }
  void FixedUpdate()
  {
    HandleMovement();
  }
  public void Move(InputAction.CallbackContext context)
    {
        movement=context.ReadValue<Vector2>();
        Debug.Log(movement);
        
    }
   void HandleMovement()
    {
        Vector3 currentPosition=rigidbody.position;
        Vector3 moveDirection=new Vector3(movement.x,0f,movement.y);
        Vector3 newPosition=currentPosition+moveDirection*(movespped*Time.fixedDeltaTime);
        rigidbody.MovePosition(newPosition);
        
    }
    



}
