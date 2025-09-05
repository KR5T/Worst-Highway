using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelFront : MonoBehaviour
{
    [SerializeField] float revolution = 300f; 
    [SerializeField] int turnValue; 
    [SerializeField] float turnDegree = 30f; 
    [SerializeField] AudioClip driftSound;
    AudioSource audi;
    private float initialYRotation; 

    void Start()
    {
        initialYRotation = transform.localEulerAngles.y; 
        audi = GetComponent<AudioSource>();
    }

    void Update()
    { 
        float targetAngle = initialYRotation + (turnValue * turnDegree);
        transform.localRotation = Quaternion.Euler(0, targetAngle, transform.localEulerAngles.z);

        Spinner(); 
    }

    public void TurnDeg(int num)
    {
        turnValue = num; 
        Invoke("soundFunc", 0.5f);
        
    }

    void Spinner()
    {
        transform.Rotate(Vector3.forward * revolution * Time.deltaTime, Space.Self);
    }

    void soundFunc(){
       if ((turnValue == 1 || turnValue == -1) && driftSound != null && audi != null)
        {
            if (!audi.isPlaying)
            {
                audi.clip = driftSound;
                audi.Play();
            }
        }
        else if (audi != null)
        {
            audi.Stop();
        } 
    }

}


