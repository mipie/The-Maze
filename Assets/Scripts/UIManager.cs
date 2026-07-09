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
    public float timer = 720f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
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
}
