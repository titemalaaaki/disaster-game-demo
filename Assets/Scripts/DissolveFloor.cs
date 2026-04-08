using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DissolveFloor : MonoBehaviour
{
    public GameObject dissolveFloor;
    public GameObject appearFloor;
    public bool thisFloorLeaveUncheckWillDissolve;
    public bool otherFloor;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            dissolveFloor.SetActive(thisFloorLeaveUncheckWillDissolve);
            appearFloor.SetActive(otherFloor);

        }
    }
}
