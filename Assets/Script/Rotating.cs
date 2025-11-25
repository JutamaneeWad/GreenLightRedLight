using System.Collections;
using UnityEngine;

public class Rotating : MonoBehaviour
{
    public Transform lookToTransform;
    public Transform lookAwayTransform;
    public bool flipLook = false;
    public float degreesPersec;

    private bool startRotate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(RotationHandler());
    }

    // Update is called once per frame
    void Update()
    {
        if (startRotate == true) 
        {
            transform.localRotation = Quaternion.Euler(new Vector3(0, 0, transform.localRotation.eulerAngles.z + degreesPersec * Time.deltaTime));
        }
    }

    IEnumerator RotationHandler()
    {
        while (true)
        {
            float randomTimer = Random.Range(1, 5);

            degreesPersec = 180 / randomTimer;

            yield return new WaitForSeconds(randomTimer);
            startRotate = !startRotate;
        }
    }


    
}
