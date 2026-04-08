using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cinemachine;
using UnityEngine.SceneManagement;
using Unity.Mathematics;

public class MainMenuUI : MonoBehaviour
{
    public Button playButtonInteract;
    public Button quitButtonInteract;
    public CinemachineVirtualCamera VirtualCamera;
    public TextMeshProUGUI playButton;
    public TextMeshProUGUI quitButton;
    public Image fadeImage;
    public AnimationCurve curve;
    public float fadeDuration = 1f;
    public string sceneName;

    float glowValue = 0f, smoothVelocity, newCameraFOV = 45, addSpeed;
    public float characterSpacing, delay, smoothTime;
    bool playButtonClick, quitButtonClick ,coroutineIsRunning;
    float t;

    private void Start()
    {
        StartCoroutine(FadeIn());
        StartCoroutine(FadeInText());   
        StartCoroutine(FadeInTextQuit());
    }

    private void Update()
    {
        playButton.fontMaterial.SetFloat("_GlowOffset", glowValue);
        quitButton.fontMaterial.SetFloat("_GlowOffset", glowValue);

        if (playButtonClick)
        {
            StartCoroutine(startSpacing(delay));
            IEnumerator startSpacing(float delay)
            {
                t += Time.deltaTime;
                glowValue = Mathf.Lerp(0, 1, Time.deltaTime);
                float normalizedTime = curve.Evaluate(t);
                playButton.characterSpacing = Mathf.Lerp(playButton.characterSpacing, 107.3f, normalizedTime);
                playButton.alpha = Mathf.Lerp(playButton.alpha, 0, normalizedTime);

                quitButton.alpha = Mathf.Lerp(playButton.alpha, 0, normalizedTime);
                quitButtonInteract.interactable = false;

                yield return new WaitForSeconds(delay);
                VirtualCamera.m_Lens.FieldOfView = Mathf.SmoothDamp(VirtualCamera.m_Lens.FieldOfView, newCameraFOV, ref smoothVelocity, smoothTime);
                if(playButtonClick && coroutineIsRunning)
                {
                    coroutineIsRunning = false;
                    StartCoroutine(FadeOut());
                }
                if (Mathf.Abs(newCameraFOV - VirtualCamera.m_Lens.FieldOfView) < 0.1f)
                {
                    SceneManager.LoadScene(sceneName);
                    playButtonClick = false;
                }
            }
        }else if (quitButtonClick)
        {
            StartCoroutine(startSpacing(delay));
            IEnumerator startSpacing(float delay)
            {
                t += Time.deltaTime;
                glowValue = Mathf.Lerp(0, 1, Time.deltaTime);
                float normalizedTime = curve.Evaluate(t);
                quitButton.characterSpacing = Mathf.Lerp(quitButton.characterSpacing, 107.3f, normalizedTime);
                quitButton.alpha = Mathf.Lerp(quitButton.alpha, 0, normalizedTime);

                playButton.alpha = Mathf.Lerp(playButton.alpha, 0, normalizedTime);
                playButtonInteract.interactable = false;

                yield return new WaitForSeconds(delay);
                VirtualCamera.m_Lens.FieldOfView = Mathf.SmoothDamp(VirtualCamera.m_Lens.FieldOfView, newCameraFOV, ref smoothVelocity, smoothTime );
                if(quitButtonClick && coroutineIsRunning)
                {
                    coroutineIsRunning = false;
                    StartCoroutine(FadeOut());
                }
                if(Mathf.Abs(newCameraFOV - VirtualCamera.m_Lens.FieldOfView) < 0.1f)
                {
                    Quit();
                    quitButtonClick = false;
                }
            }
        }

        if (playButton.alpha >= 1f)
        {
            playButtonInteract.interactable = true;
        }
        else
        {
            playButtonInteract.interactable = false;
        }

        if(quitButton.alpha >= 1f)
        {
            quitButtonInteract.interactable = true;
        }
        else
        {
            quitButtonInteract.interactable = false;
        }
    }

    public IEnumerator FadeOut()
    {
        Color color = fadeImage.color;
        float alpha = 0f;

        while (alpha < 1f)
        {
            alpha += addSpeed * Time.deltaTime / fadeDuration;
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }

    }

    public IEnumerator FadeInText()
    {
        Color color = playButton.color;
        float alpha = 0f;

        while (alpha < 1f)
        {
            alpha += 2 * Time.deltaTime / fadeDuration;
            color.a = alpha;
            playButton.color = color;
            yield return null;
        }
    }

    public IEnumerator FadeInTextQuit()
    {
        Color color = quitButton.color;
        float alpha = 0f;

        while (alpha < 1f)
        {
            alpha += 2 * Time.deltaTime / fadeDuration;
            color.a = alpha;
            quitButton.color = color;
            yield return null;
        }
    }


    public IEnumerator FadeIn()
    {
        Color color = fadeImage.color;
        float alpha = 1f;

        while (alpha > 0f)
        {
            alpha -= Time.deltaTime / fadeDuration;
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }
    }


    public void PlayButton()
    {
        coroutineIsRunning = true;
        playButtonClick = true;
        addSpeed = 2f;
    }

    public void QuitButton()
    {
        coroutineIsRunning = true;
        quitButtonClick = true;
        addSpeed = 2f;
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
