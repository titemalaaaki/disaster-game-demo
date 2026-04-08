using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Animation anim;
    public Animator animator;
    public float endAnimate;
    bool animateEnded;
    bool getStand;
    PlayerMovement playerMovement;
    public float fadeDuration = 1f;
    public Image fadeImage;
    CinemachineImpulseSource impulse;
    public Collider eventCol;
    [SerializeField]public float flickTimer;

    private void Start()
    {
        playerMovement = GameObject.Find("Human").GetComponent<PlayerMovement>();
        impulse = GetComponent<CinemachineImpulseSource>();
        animateEnded = false;
        flickTimer = Random.Range(.1f, 1f);
        StartCoroutine(EndAnimate(endAnimate));
        StartCoroutine(FadeOut());
        InvokeShake();
    }

    public void InvokeShake()
    {
        Invoke("CamShake", 0.1f);
    }

    private void Update()
    {

        if (animateEnded)
        {
           getStand = true;
           animator.SetBool("Stand", getStand);
           if(animateEnded &&  getStand && playerMovement.standAnimationDone)
            {
                float anima = animator.GetLayerWeight(1);
                anima = Mathf.Lerp(anima, 0f, Time.deltaTime * 2);
                animator.SetLayerWeight(1, anima);
            }
          
        }
    }

    IEnumerator EndAnimate(float end)
    {
        yield return new WaitForSeconds(end);
        animateEnded = true;
    }

    public IEnumerator FadeOut()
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
    void CamShake()
    {
        impulse.GenerateImpulseWithForce(10);

    }

    public Light flicklight;
    public IEnumerator FlickerLight(float time)
    {
        flicklight.enabled = !flicklight.enabled;
        yield return new WaitForSeconds(time);
        StartCoroutine(FlickerLight(flickTimer));
    }

}
