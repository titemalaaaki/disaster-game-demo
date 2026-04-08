using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireExtuingisher : MonoBehaviour
{
    public TurnOffFire fire;
    public GameObject deleteDialogue;
    public ChatBubble chatBubble;
    public float textSpeed;
    public string text;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            chatBubble.StartWritingEffect(text, textSpeed);
            Destroy(deleteDialogue);
            fire.fireExtuingisherGone = true;
            Destroy(this.gameObject);
        }
    }
}
