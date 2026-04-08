using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [HideInInspector] public Vector3 moveDirection;
    [HideInInspector] public Vector3 targetDirection = Vector3.zero;
    public Joystick joystick;

    public float moveSpeed;
    public float runningSpeed;
    public float rotationSpeed;
    [HideInInspector]public bool standAnimationDone;

    Rigidbody playerRigidBody;
    private void Awake()
    {
        InIt();
    }
    void InIt()
    {
        playerRigidBody = GetComponent<Rigidbody>();
    }
    private void FixedUpdate()
    {
        if (joystick.movementStop)
            return;
        if (standAnimationDone)
        {
            HandleMovement();
            HandleRotation();
        }
    }

    private void HandleMovement()
    {
        moveDirection = new Vector3(joystick.horizontalInput, 0f, joystick.verticalInput);

        if(joystick.knobRampingValue < 0.5f)
        {
            moveDirection = moveDirection * moveSpeed * joystick.knobRampingValue;
        }
        else if(joystick.knobRampingValue > 0.5f)
        {
            moveDirection = moveDirection * runningSpeed * joystick.knobRampingValue;
        }

        Vector3 movementVelocity = moveDirection;
        playerRigidBody.velocity = movementVelocity;
    }

    private void HandleRotation()
    {
        targetDirection = new Vector3(joystick.horizontalInput, 0f, joystick.verticalInput);
        targetDirection.Normalize();

        if(targetDirection == Vector3.zero)
            targetDirection = transform.forward;

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        Quaternion playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        transform.rotation = playerRotation;
    }

    public void SetAnimationTrue()
    {
        standAnimationDone = true;
    }
}
