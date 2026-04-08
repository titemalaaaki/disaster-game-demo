using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TurnOffFire : MonoBehaviour
{
    public GameObject equippedFireExtuingisher;
    public Animator playerAnimator;
    public Joystick joystick;
    public ParticleSystem particle1, particle2, particle3, extinguish;
    Collider col;

    bool startPoseAnimation = false, donePoseAnimation = false;

    private void Start()
    {
        equippedFireExtuingisher.SetActive(false);
        extinguish.Stop();
        col = GetComponent<Collider>();
    }

    private void Update()
    {
        ExtinguishAnimation();
        StandAnimation();
    }

    [HideInInspector]public bool fireExtuingisherGone = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(fireExtuingisherGone)
            {
                StartCoroutine(StartSquirt());
                col.enabled = false;
            }
        }
    }

    IEnumerator StartSquirt()
    {
        joystick.movementStop = true;
        startPoseAnimation = true;
        extinguish.Play();
        equippedFireExtuingisher.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        startPoseAnimation = false;
        particle1.Stop();
        particle2.Stop();
        particle3.Stop();
        extinguish.Stop();
        donePoseAnimation = true;
        yield return new WaitForSeconds(1.5f);
        equippedFireExtuingisher.SetActive(false);
        joystick.movementStop = false;
        donePoseAnimation =false;
        Destroy(gameObject);
        
    }

    public void ExtinguishAnimation()
    {
        if (startPoseAnimation)
        {
            float interpolate = playerAnimator.GetLayerWeight(2);
            interpolate = Mathf.Lerp(interpolate, 1f, Time.deltaTime * 4);
            playerAnimator.SetLayerWeight(2, interpolate);
        }
    }

    public void StandAnimation()
    {
        if (donePoseAnimation)
        {
            float interpolate = playerAnimator.GetLayerWeight(2);
            interpolate = Mathf.Lerp(interpolate, 0f, Time.deltaTime * 2);
            playerAnimator.SetLayerWeight(2, interpolate);
        }
    }
}
