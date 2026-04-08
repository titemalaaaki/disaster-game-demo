using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DoorManager : MonoBehaviour
{
    Animator animator;
    [SerializeField]public bool doorHit;
    public Joystick joystick;
    public Transform teleporter;
    public Rigidbody player;
    public bool doorfinished = false;

    PlayerMovement playerMovement;
    [SerializeField]public float fadeDuration = 1f;
    public Image fadeImage;

    public bool isDoorInteractable = false;


    public ChatBubble chatBubble;
    public float textSpeed;
    public string text;


    private void Start()
    {
        playerMovement = GameObject.Find("Human").GetComponent<PlayerMovement>();   
        joystick = GameObject.Find("Joystick").GetComponent<Joystick>();
        animator = this.GetComponent<Animator>();
    }
    private void Update()
    {
        if (!isDoorInteractable)
            return;
        if (doorHit)
        {
            StartCoroutine(FadeInFadeOut());
            joystick.movementStop = true;
            SetCollisionsEnabled(false);
            animator.SetBool("DoorOpen", doorHit);
            doorHit = false;
        }
    }

    public void DoorOpenFinished()
    {
        doorfinished = true;
    }
    private void SetCollisionsEnabled(bool enabled)
    {
        Collider[] colliders = GetComponentsInChildren<Collider>();

        foreach (Collider collider in colliders)
        {
            collider.enabled = enabled;
        }
    }

    public IEnumerator FadeInFadeOut()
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

        yield return new WaitForSeconds(Time.deltaTime / fadeDuration);
        animator.SetBool("DoorOpen", false);
        Quaternion newRotation = transform.parent.gameObject.transform.rotation;
        newRotation.y = 90f;


        player.Move(teleporter.position, newRotation);

        // Do something here while the screen is faded out
        Debug.Log("Screen is faded out");

        alpha = 1f;
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime / fadeDuration;
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }

        if (doorfinished)
        {
            SetCollisionsEnabled(true);
            animator.SetBool("DoorOpen", doorHit);
            joystick.movementStop = false;
            doorfinished = false;

        }


        // Do something here after the screen is faded back in
        Debug.Log("Screen is faded in");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           if(!isDoorInteractable)
           {
                chatBubble.StartWritingEffect(text, textSpeed);
                
           }
           else
           {
                
                doorHit = true;
           }
        }
    }
}
