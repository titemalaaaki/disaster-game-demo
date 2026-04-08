using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondShake : MonoBehaviour
{
    GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameManager.StartCoroutine(gameManager.FlickerLight(gameManager.flickTimer));
            gameManager.InvokeShake();
            Destroy(this.gameObject);
        }

    }

}
