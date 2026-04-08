using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LastDoor : MonoBehaviour
{
    public CrowbarFunction crowbarFunction;
    public GameManager2 GameManager;
    public ChatBubble chatBubble;
    public float textSpeed;
    public string text;

    [HideInInspector]
    public bool gotCrowbar = false;

    public GameObject tmp;
    public GameObject[] listsToDestroy;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            if (gotCrowbar)
            {
                StartCoroutine(FadeIn());
            }
            else
            {
                chatBubble.StartWritingEffect(text, textSpeed);
                StartCoroutine(StartShake());
                crowbarFunction.doorExec = true;
            }
        }
    }

    IEnumerator StartShake()
    {
        yield return new WaitForSeconds(.9f);
        GameManager.InvokeShake();
    }

    public float fadeDuration = 1f;
    public Image fadeImage;

    public IEnumerator FadeIn()
    {
        Color color = fadeImage.color;
        float alpha = 0f;

        while (alpha < 1f)
        {
            alpha += Time.deltaTime / fadeDuration;
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }

        yield return new WaitForSeconds (fadeDuration);
        tmp.SetActive(true);
        Destroy(listsToDestroy[listsToDestroy.Length]);
    }
}
