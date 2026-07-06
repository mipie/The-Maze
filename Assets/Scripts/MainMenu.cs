using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject controlPanel;
    
    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void OpenControlPanel()
    {
        controlPanel.SetActive(true);
    }

    public void CloseControlPanel()
    {
        controlPanel.SetActive(false);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
}
