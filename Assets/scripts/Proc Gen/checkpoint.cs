using UnityEngine;

public class checkpoint : MonoBehaviour
{
    [SerializeField] float checkpointTimeExtension=5f;
    GameManager gameManager;
    const string playerString="Player";
   
    void Start()
    {
        gameManager=FindAnyObjectByType<GameManager>();
        
    }

     void OnTriggerEnter(Collider other) {
        if (other.CompareTag(playerString))
        {
            gameManager.IncreaseTime(checkpointTimeExtension);
        }
        
    }
}
