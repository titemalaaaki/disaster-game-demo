using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
	public Transform camTransform;

	public float shakeAmount = 0.7f;
	public float shakeSpeed;
	public float timeLeft;
	private float timeLimit;

	Vector3 originalPos;
	public Transform newCameraPosition;
	
    private void Start()
    {
        timeLimit = timeLeft;
    }
    void OnEnable()
	{
		newCameraPosition.transform.position = camTransform.position;
		originalPos = camTransform.localPosition;
	}

	void Update()
	{
		timeLeft -= Time.deltaTime;
		if(timeLeft <= 0)
		{
			timeLeft = timeLimit;
			LoopingTask();
		}
        camTransform.localPosition = Vector3.Lerp(camTransform.localPosition, 
			newCameraPosition.transform.localPosition, shakeSpeed * Time.deltaTime);
    }

    void LoopingTask()
	{
		newCameraPosition.transform.localPosition = originalPos + Random.insideUnitSphere * shakeAmount;
	}
}