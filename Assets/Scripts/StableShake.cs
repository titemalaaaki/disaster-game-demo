using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StableShake : MonoBehaviour
{
    public GameManager2 gameManager;

    private void OnTriggerEnter(Collider other)
    {
        StartCoroutine(ChatBubble());
    }

    IEnumerator ChatBubble()
    {
        gameManager.InvokeShake();
        yield return new WaitForSeconds(.5f);
        chatBubble.StartWritingEffect(text, textSpeed);
        Destroy(gameObject);
    }

    public ChatBubble chatBubble;
    public float textSpeed;
    public string text;
}
