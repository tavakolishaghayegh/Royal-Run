using UnityEngine;

public class playercollisionhandler : MonoBehaviour
{
  [SerializeField] Animator animator;
  [SerializeField]float collisionCooldown=1f;
  [SerializeField]float adjustChangeMoveSpeedAmount=-2f;
  const string hitString="Hit";
  float cooldownTimer=0f;
  levelgenerator levelgenerator;
   void Start() {
    levelgenerator=FindAnyObjectByType<levelgenerator>();
    
  }
  void Update()
  {
    cooldownTimer += Time.deltaTime;
  }
  void OnCollisionEnter(Collision other)
  {
    if(cooldownTimer<collisionCooldown)return;
    levelgenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
    animator.SetTrigger(hitString);
    cooldownTimer=0f;
    
  }
}
