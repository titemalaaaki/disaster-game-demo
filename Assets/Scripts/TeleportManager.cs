using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeleportManager : MonoBehaviour
{
    public Transform teleporter;
    public Rigidbody player;
    public Image fadeImage;
    public Joystick joystick;
    [SerializeField] public float fadeDuration = 1f;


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
        Quaternion newRotation = transform.gameObject.transform.rotation;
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

        joystick.movementStop = false;
        // Do something here after the screen is faded back in
        Debug.Log("Screen is faded in");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            joystick.movementStop = true;
            StartCoroutine(FadeInFadeOut());
        }
    }
}
