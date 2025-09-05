using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wheel : MonoBehaviour
{
    [SerializeField] float revolution = 300f;
    bool isColliding = false;
    
    void Update()
    {
       Spinner();
    }

    void Spinner(){
         if(isColliding == false){
            transform.Rotate(Vector3.forward*revolution*Time.deltaTime);
        }
        else{
            return;
        }
    }

    private void OnTriggerEnter(Collider x) {
        isColliding = true;  
    }
}
