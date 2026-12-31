using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerController PlayerController;
    [SerializeField] TMP_Text TimeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float startTime=5f;
    float timeLeft;
    bool gameOver=false;

     void Start()
    {
        timeLeft=startTime;

        
    }
  void Update()
  {
    DecreaseTime();
    
    
  }
  void DecreaseTime()
    {
    if (gameOver)
        return;

    timeLeft -= Time.deltaTime;

    TimeText.text = timeLeft.ToString("F1");

    if (timeLeft <= 0f)
    {
        GameOver();
    }
   }
 
  
  void GameOver()
    {
        gameOver=true;
        PlayerController.enabled=false;
        gameOverText.SetActive(true);
        Time.timeScale=0.1f;
        
    }



}
