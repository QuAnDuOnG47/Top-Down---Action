using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class NextScene : MonoBehaviour
{   
    [SerializeField] private string sceneName;
    [SerializeField] private string sceneTransitionName;
    float waitToLoadTime = 1f;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            SecmentManager.Instance.SetTransitionName(sceneTransitionName);
            FadeController.Instance.FadeOut();
            StartCoroutine(LoadSceneRoutine());
        }
    }

    IEnumerator LoadSceneRoutine()
    {
        while(waitToLoadTime >= 0)
        {
            waitToLoadTime -= Time.deltaTime;
            yield return null ;
        }

        SceneManager.LoadScene(sceneName);
    }
}
