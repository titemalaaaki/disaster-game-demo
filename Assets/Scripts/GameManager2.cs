using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager2 : MonoBehaviour
{
    public Animator playerAnimator;
    public PlayerMovement playerMovement;
    public Joystick joystick;
    CinemachineImpulseSource impulse;

    public float fadeDuration = 1f;
    public Image fadeImage;
    private void Start()
    {
        joystick.movementStop = false;
        playerMovement.standAnimationDone = true;
        playerAnimator.SetLayerWeight(1, 0);
        impulse = GetComponent<CinemachineImpulseSource>();
        StartCoroutine(EarthQuake());
        StartCoroutine(FadeIn());
    }


    IEnumerator EarthQuake()
    {
        yield return new WaitForSeconds(10);
        InvokeShake();
        yield return new WaitForSeconds(.2f);
        chatBubble.StartWritingEffect(text, textSpeed);
    }

    void CamShake()
    {
        impulse.GenerateImpulseWithForce(10);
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
    public void InvokeShake()
    {
        Invoke("CamShake", 0.1f);
    }

    public ChatBubble chatBubble;
    public float textSpeed;
    public string text;
}
