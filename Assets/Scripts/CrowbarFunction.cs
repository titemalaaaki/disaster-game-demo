using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrowbarFunction : MonoBehaviour
{
    [HideInInspector]
    public bool doorExec = false;

    public LastDoor lastDoor;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(doorExec)
            {
                lastDoor.gotCrowbar = true;
                Destroy(gameObject);
            }
        }
    }
}
