using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChargingMaze : MonoBehaviour
{
    public Image progressBar;   
    public float chargingTime;
    
    private void Start()
    {
        if (progressBar == null)
        {
            Debug.LogError("progressBar n'est pas assigné dans l'Inspector!");
            return;
        }
        StartCoroutine(ChargingCoroutine());
    }
    
    private IEnumerator ChargingCoroutine()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Game");
        asyncLoad.allowSceneActivation = false;

        float fakeProgress = 0f;
        float fakeDuration = 3f; // secondes que la barre prend pour se remplir

        while (fakeProgress < 1f)
        {
            fakeProgress += Time.deltaTime / fakeDuration;
            progressBar.fillAmount = Mathf.Clamp01(fakeProgress);
            yield return null;
        }

        progressBar.fillAmount = 1f;
        asyncLoad.allowSceneActivation = true;
    }
}
