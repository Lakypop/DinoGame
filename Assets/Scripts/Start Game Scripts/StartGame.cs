using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class StartGame : MonoBehaviour
{ 
    private bool loadScene = false;

    [SerializeField]
    private int scene;
    [SerializeField]
    private Text loadingText;
    
    [Header("Fade Settings")]
    [SerializeField]
    private Image fadePanel; // Панель для затемнения
    [SerializeField]
    private float fadeSpeed = 1f;

    void Update() {
        if (Input.GetKeyUp(KeyCode.Space) && loadScene == false) {
            loadScene = true;
            loadingText.text = "Loading...";
            StartCoroutine(LoadWithFadeSequence());
        }

        if (loadScene == true) {
            loadingText.color = new Color(loadingText.color.r, loadingText.color.g, loadingText.color.b, Mathf.PingPong(Time.time, 1));
        }
    }

    IEnumerator LoadWithFadeSequence() {
        // Шаг 1: Ждем 3 секунды с мигающим текстом
        yield return new WaitForSeconds(3);
        
        // Шаг 2: Затемняем экран
        yield return StartCoroutine(FadeOut());
        
        // Шаг 3: Загружаем сцену
        SceneManager.LoadScene(scene);
    }

    private IEnumerator FadeOut() {
        if (fadePanel == null) yield break;
        
        fadePanel.gameObject.SetActive(true);
        float t = 0f;

        while (t < 1f) {
            t += Time.deltaTime * fadeSpeed;
            fadePanel.color = new Color(0f, 0f, 0f, t);
            yield return null;
        }
    }
}