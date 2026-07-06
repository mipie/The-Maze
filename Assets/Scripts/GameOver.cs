using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public List<GameObject> stars;
    public List<GameObject> noStars;
    public int score;
    public int timeRemaining;

    private void Start()
    {
        ShowStars();
    }
    
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    private void ShowStars()
    {
        if (stars.Count < 3 || noStars.Count < 3)
        {
            Debug.LogError("Please assign 3 stars and 3 noStars in the Inspector!");
            return;
        }
        switch (score)
        {
            case 0:
                noStars[0].SetActive(true);
                noStars[1].SetActive(true);
                noStars[2].SetActive(true);
                break;
            case 1:
                stars[0].SetActive(true);
                noStars[1].SetActive(true);
                noStars[2].SetActive(true);
                break;
            case 2:
                stars[0].SetActive(true);
                stars[1].SetActive(true);
                noStars[2].SetActive(true);
                break;
            case 3:
                stars[0].SetActive(true);
                stars[1].SetActive(true);
                stars[2].SetActive(true);
                break;
        }
    }
}
