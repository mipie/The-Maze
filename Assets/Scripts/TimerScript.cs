using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerScript : MonoBehaviour
{
    public float timer = 1500f;
    public TextMeshProUGUI timerText;
    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        timer = Mathf.Max(timer, 0);

        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        
        timerText.text = "Time remaining: " + minutes.ToString("00") + ":" + seconds.ToString("00");
        
        if (timer <= 0)
        {
            timerText.color = Color.red;
            PlayerPrefs.SetFloat("TimeRemaining", timer);
            SceneManager.LoadScene("GameOver");
        }
    }
}
