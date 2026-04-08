using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorManager : MonoBehaviour
{
    Joystick joystick;
    Animator animator;

    [HideInInspector]public int rampValue;

    private void Awake()
    {
        joystick = GameObject.Find("Joystick").GetComponent<Joystick>();
        animator = GetComponent<Animator>();
        rampValue = Animator.StringToHash("Ramp");
    }
    private void Update()
    {
        //UpdateAnimatorValues(joystick.knobRampingValue);
        animator.SetFloat(rampValue, joystick.knobRampingValue, 0.1f, Time.deltaTime);
        
    }

    public void UpdateAnimatorValues(float ramp)
    {
        float rampingValue;

        #region SnappedValue
        if (ramp > 0 && ramp < 0.55f)
        {
            rampingValue = 0.5f;
        }
        else if (ramp > 0.55f)
        {
            rampingValue = 1;
        }
        else
        {
            rampingValue = 0;
        }
        #endregion

        animator.SetFloat(rampValue, rampingValue, 0.1f, Time.deltaTime);
    }

}
