using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityFunction : MonoBehaviour
{
    Rigidbody playerRigidBody;
    public LayerMask groundLayerMask;
    public Transform groundDetector;
    public float groundDetectorSphere;

    [Header("Falling")]
    public float inAirTimer;
    public float fallingVelocity;

    private void Start()
    {
        playerRigidBody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        FallingInput();
    }
    private void FallingInput()
    {
        if (!isGrounded())
        {
            playerRigidBody.AddForce(Vector3.down * fallingVelocity * inAirTimer / 2.5f, ForceMode.Impulse);
            inAirTimer = inAirTimer + Time.deltaTime;
        }
        else
        {

            inAirTimer = 0;
        }
    }

    public bool isGrounded()
    {
        return Physics.CheckSphere(groundDetector.position, groundDetectorSphere, groundLayerMask);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(groundDetector.position, groundDetectorSphere);
    }

}
