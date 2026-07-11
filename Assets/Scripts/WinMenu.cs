using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    public List<GameObject> noStars;
    public List<GameObject> stars;
    public int currentStar = 3;
    public TextMeshProUGUI timeText;
    public void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        var t = PlayerPrefs.GetFloat("TimeRemaining", 0);
        var minutes = Mathf.FloorToInt(t / 60);
        var seconds = Mathf.FloorToInt(t % 60);
        timeText.text = "Time Remaining: " + minutes.ToString("00") + ":" + seconds.ToString("00");
        ShowStars();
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
