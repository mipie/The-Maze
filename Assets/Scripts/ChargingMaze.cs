using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChargingMaze : MonoBehaviour
{
    public Image progressBar;
    
    private void Start()
    {
        if (progressBar == null)
        {
            Debug.LogError("progressBar is not assigned to the Inspector!");
            return;
        }
        StartCoroutine(ChargingCoroutine());
    }
    
    private IEnumerator ChargingCoroutine()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Game");
        if (asyncLoad == null)
        {
            Debug.LogError("Scene 'Game' could not be loaded. Check Build Settings.");
            yield break;
        }
        asyncLoad.allowSceneActivation = false;

        float fakeProgress = 0f;
        float fakeDuration = 3f;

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
