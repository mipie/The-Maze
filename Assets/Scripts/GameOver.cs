using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public List<GameObject> stars;
    public List<GameObject> noStars;
    public int currentStar;
    public TextMeshProUGUI timeRemaining;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        ShowStars();
        var t = PlayerPrefs.GetFloat("TimeRemaining", 0);
        var minutes = Mathf.FloorToInt(t / 60);
        var seconds = Mathf.FloorToInt(t % 60);
        timeRemaining.text = "Time remaining: " + minutes.ToString("00") + ":" + seconds.ToString("00");
    }
    
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    private void ShowStars()
    {
        currentStar = PlayerPrefs.GetInt("Collectibles", 0);
        if (stars.Count < 3 || noStars.Count < 3)
        {
            Debug.LogError("Please assign 3 stars and 3 noStars in the Inspector!");
            return;
        }
        for (var i = 0; i < 3; i++)
        {
            if (i < currentStar)
            {
                stars[i].SetActive(true);
            }

            if (i >= currentStar)
            {
                noStars[i].SetActive(true);
            }
        }
    }
}
