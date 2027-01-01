using System;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerController PlayerController;
    [SerializeField] TMP_Text TimeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float startTime=5f;
    float timeLeft;
     bool gameOver=false;
     public bool GameOver=>gameOver;
     void Start()
    {
        timeLeft=startTime;

        
    }
  void Update()
  {
    DecreaseTime();
    
    
  }
  public void IncreaseTime(float amount)
    {
        timeLeft+= amount;
    }
  public bool Returnsameover()
    {
        return gameOver;
    }
  void DecreaseTime()
    {
    if (gameOver)
        return;

    timeLeft -= Time.deltaTime;

    TimeText.text = timeLeft.ToString("F1");

    if (timeLeft <= 0f)
    {
        PlayerGameOver();
    }
   }
 
  
  void PlayerGameOver()
    {
        gameOver=true;
        PlayerController.enabled=false;
        gameOverText.SetActive(true);
        Time.timeScale=0.1f;
        
    }

  
}
