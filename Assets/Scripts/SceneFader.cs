using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    [SerializeField] private Image _fadeImage;
    [SerializeField] private float _fadeDuration = 1f;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
            StartCoroutine(FadeIn());
        else
            _fadeImage.color = new Color(0, 0, 0, 0);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    private IEnumerator FadeOutAndLoad(string sceneName)
    {
        float t = 0f;
        while (t < _fadeDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / _fadeDuration);
            _fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeIn()
    {
        _fadeImage.color = new Color(0, 0, 0, 1);
        float t = 0f;
        while (t < _fadeDuration)
        {
            t += Time.deltaTime;
            float a = 1f - Mathf.Clamp01(t / _fadeDuration);
            _fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }
    }
}
