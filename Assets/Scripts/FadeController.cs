using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeController : MonoBehaviour
{
   public static FadeController Instance;
   [SerializeField] private Image fadeImage;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        StartCoroutine(FadeInRoutine(1f));
    }

    public void FadeIn(float time = 1f)
    {
        StartCoroutine(FadeInRoutine(time));
    }

    public void FadeOut(float time = 1f)
    {
        StartCoroutine(FadeOutRoutine(time));
    }

    IEnumerator FadeInRoutine(float time = 1f)
    {
        float t = 0f;
        Color color = fadeImage.color;
        color.a = 1f;
        fadeImage.color = color;

        while (t < time)
        {
            t += Time.deltaTime;
            color.a = 1 - (t/time);
            fadeImage.color = color;
            yield return null;
        }
    }

    IEnumerator FadeOutRoutine(float time = 1f)
    {
        float t = 0f;
        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        while (t < time)
        {
            t += Time.deltaTime;
            color.a = t/time;
            fadeImage.color = color;
            yield return null;
        }
    }
}
