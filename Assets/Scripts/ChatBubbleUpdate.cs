using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChatBubbleUpdate : MonoBehaviour
{
    public ChatBubble chatBubble;
    public float textSpeed;
    public string text;

    private void OnTriggerEnter(Collider other)
    {
        chatBubble.StartWritingEffect(text, textSpeed);
    }
}
