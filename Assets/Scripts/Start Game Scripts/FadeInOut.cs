using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeInOut : MonoBehaviour
{
    public Image fadePanel;
    public float fadeSpeed = 1f;

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    // Метод для загрузки сцены
    public void FadeAndLoadScene(string Mir)
    {
        StartCoroutine(FadeOutAndLoad(Mir));
    }

    // Метод для выполнения действия после затемнения
    public void FadeAndExecuteAction(Action action)
    {
        StartCoroutine(FadeOutAndExecute(action));
    }

    // Комбинированный метод
    public void FadeLoadSceneAndExecute(string Mir, Action action)
    {
        StartCoroutine(FadeOutLoadAndExecute(Mir, action));
    }

    private IEnumerator FadeIn()
    {
        float t = 1f;

        while (t > 0f)
        {
            t -= Time.deltaTime * fadeSpeed;
            fadePanel.color = new Color(0f, 0f, 0f, t);
            yield return null;
        }
        
        fadePanel.gameObject.SetActive(false); // Делаем панель неактивной после появления
    }

    private IEnumerator FadeOutAndLoad(string Mir)
    {
        fadePanel.gameObject.SetActive(true);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            fadePanel.color = new Color(0f, 0f, 0f, t);
            yield return null;
        }

        SceneManager.LoadScene(Mir);
    }

    private IEnumerator FadeOutAndExecute(Action action)
    {
        fadePanel.gameObject.SetActive(true);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            fadePanel.color = new Color(0f, 0f, 0f, t);
            yield return null;
        }

        action?.Invoke();
    }

    private IEnumerator FadeOutLoadAndExecute(string Mir, Action action)
    {
        fadePanel.gameObject.SetActive(true);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            fadePanel.color = new Color(0f, 0f, 0f, t);
            yield return null;
        }

        action?.Invoke();
        SceneManager.LoadScene(Mir);
    }
}