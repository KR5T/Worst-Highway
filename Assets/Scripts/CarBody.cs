using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarBody : MonoBehaviour
{   
    private Wheel[] wheels;
    private ScoreTable score;

    void Start() {
        wheels = GetComponentsInChildren<Wheel>(); 
        score = FindObjectOfType<ScoreTable>();
    }

    private void OnCollisionEnter(Collision other) {

        if(other.gameObject.CompareTag("Ground")) {return;}

        if(other.gameObject.CompareTag("Obstacle") || other.gameObject.CompareTag("Police")){ 

            if (wheels != null && wheels.Length > 0) {
                for (int i=0 ; i<wheels.Length ; i++) {
                    if (wheels[i] != null) {
                        wheels[i].enabled = false; 
                    }
                }
            } 
            if(score != null){
                score.scoreMultiplier = 0;
            } 
        }
        
    }
}