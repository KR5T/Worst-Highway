using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraManager : MonoBehaviour
{
    public CinemachineVirtualCamera[] cameras;
    int camVal;
    public CinemachineVirtualCamera startCam;
    private CinemachineVirtualCamera currentCam;
   
   void Start()
   {
        currentCam = startCam;

        for(int i=0 ; i<cameras.Length ; i++){
            if(cameras[i] == currentCam){
                cameras[i].Priority = 11; 
            }
            else{
                cameras[i].Priority = 10;
            }
        }
   }

    void Update()
    {
        
        if(camVal == 1){
            switchCameras();
            camVal=0;
        }
    }

    void switchCameras(){
        
        for(int i=0 ; i<cameras.Length ; i++){
            Debug.Log("i: "+i);
            if(cameras[i] == currentCam){
                cameras[i].Priority = 10;
                int nextIndex = (i+1) % cameras.Length; 
                cameras[nextIndex].Priority = 11;
                currentCam =cameras[nextIndex];
                break; 
            }
        }
    }

    public void pressed(int value){
        camVal = value; 
    }
}