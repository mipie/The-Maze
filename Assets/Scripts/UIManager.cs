using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public Image staminaBar;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI collectibleText;
    public float timer = 720f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        TimerController();
        CollectibleCollected();
    }

    private void TimerController()
    {
        timer -= Time.deltaTime;
        timer = Mathf.Max(timer, 0);
        
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        timerText.text = "Time remaining: " + minutes.ToString("00") + ":" + seconds.ToString("00");

        if (timer <= 0)
        {
            timerText.color = Color.red;
            PlayerPrefs.SetFloat("TimeRemaining", 0);
            SceneManager.LoadScene("GameOver");
        }
    }
    
    private void CollectibleCollected()
    {
        var nbrCollectibles = PlayerPrefs.GetInt("Collectibles") != 0 ?  PlayerPrefs.GetInt("Collectibles") : 0 ;
        collectibleText.text = "Stars Collected: " + nbrCollectibles.ToString();
        if (nbrCollectibles == 3) collectibleText.color = Color.green;
    }
}
