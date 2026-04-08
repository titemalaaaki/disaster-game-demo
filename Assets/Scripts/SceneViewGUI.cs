using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneViewGUI : MonoBehaviour
{
    public float size;
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, size);
    }
}
