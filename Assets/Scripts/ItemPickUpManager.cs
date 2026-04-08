using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickUpManager : MonoBehaviour
{
    public GameObject item;
    public DoorManager doorManager;

    public ChatBubble chatBubble;
    public float textSpeed;
    public string text;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            chatBubble.StartWritingEffect(text, textSpeed);
            doorManager.isDoorInteractable = true;
            Destroy(item);
        }
    }
}
