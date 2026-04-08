using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class CircleSync : MonoBehaviour
{
    public static int posID = Shader.PropertyToID("_Position");
    public static int sizeID = Shader.PropertyToID("_Size");

    public Material WallMaterial;
    public Camera mainCamera;
    public Transform rayCastOrigin;
    public LayerMask mask;
    public Color rayColor = Color.red; // The color of the ray in the Scene view
    public Vector3 offset;
    private void FixedUpdate()
    {
        CircleFunction();
    }

    void CircleFunction()
    {
        float ramp = WallMaterial.GetFloat(sizeID);
        RaycastHit hit;

        if(Physics.Linecast(mainCamera.transform.position, (offset + transform.position), out hit, mask))
        {
            ramp = Mathf.Lerp(ramp, 2f, Time.deltaTime * 6);
            WallMaterial.SetFloat(sizeID, ramp);
        }
        else
        {
            ramp = Mathf.Lerp(ramp, 0, Time.deltaTime * 6);
            WallMaterial.SetFloat(sizeID, ramp);
        }
        var view = mainCamera.WorldToViewportPoint(transform.position + offset);
        WallMaterial.SetVector(posID, view);
        Debug.DrawLine(rayCastOrigin.position, transform.position, rayColor);
    }
}
