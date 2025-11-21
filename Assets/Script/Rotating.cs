using System.Collections;
using UnityEngine;

public class Rotating : MonoBehaviour
{
    public Transform lookToTransform;
    public Transform lookAwayTransform;
    public bool flipLook = false;

    private bool startRotate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        {
            transform.localRotation = Quaternion.Euler(new Vector3(0, 0, transform.localRotation.eulerAngles.z + degreesPersec * Time.deltaTime));
        }
    }

    IEnumerator RotationHandler()
    {
        while (true)
        {
            yeild return new WaitForSeconds(1);
            startRotate = !startRotate;
        }
    }


    
}
