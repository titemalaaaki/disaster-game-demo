using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Joystick : MonoBehaviour
{
    [SerializeField]EventTrigger eventTrigger;

    public GameObject knob, knobBG;

    Vector2 knobVec ,knobTouchPos, knobOriginalPos;

    public float knobRampingValue;

    [SerializeField] public float knobMoveRadius = 2.5f;

    [HideInInspector]public float verticalInput, horizontalInput;

    float knobRadius, knobTouchRadius;

    PlayerMovement playerMovement;

    public bool movementStop = false;

    private void Start()
    {
        playerMovement = GameObject.Find("Human").GetComponent<PlayerMovement>();
        eventTrigger = GetComponent<EventTrigger>();
        knobOriginalPos = knob.transform.position;
        knobRadius = knobBG.GetComponent<RectTransform>().sizeDelta.y / knobMoveRadius; 
    }

    private void Update()
    {
        DoorCondition(movementStop);
    }

    public void DoorCondition(bool condition)
    {
        if (condition)
        {
            knobRampingValue = Mathf.Lerp(knobRampingValue, 0, Time.deltaTime * 5);
        }
        else
        {
            MovementInput();
            knobRampingValue = Mathf.Lerp(0, 1, knobTouchRadius / knobRadius);
        }
    }

    public void PointerDown()
    {
        knob.transform.position = Input.mousePosition;
        knobBG.transform.position = Input.mousePosition;
        knobTouchPos = Input.mousePosition;
    }

    public void Drag(BaseEventData baseEventData)
    {
        PointerEventData pointerEventData = baseEventData as PointerEventData;
        Vector2 dragPos = pointerEventData.position;
        knobVec = (dragPos - knobTouchPos).normalized;

        float knobDist = Vector2.Distance(dragPos, knobTouchPos);
        knobTouchRadius = knobDist;

        if(knobDist < knobRadius)
        {
            knob.transform.position = knobTouchPos + knobVec * knobDist;
        }
        else
        {
            knob.transform.position = knobTouchPos + knobVec * knobRadius;
        }
    }

    public void PointerUp()
    {
        knobTouchRadius = 0;
        knobVec = Vector2.zero;
        knob.transform.position = knobOriginalPos;
        knobBG.transform.position = knobOriginalPos;
        knobRampingValue = 0;
    }
    
    private void MovementInput()
    {
        verticalInput = knobVec.y;
        horizontalInput = knobVec.x; 
    }
}
