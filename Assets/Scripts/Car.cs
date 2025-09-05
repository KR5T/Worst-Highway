using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Car : MonoBehaviour
{
    [SerializeField] public float speedVal = 10f;
    [SerializeField] float speedGain = 2f;
    [SerializeField] float turnSpeed = 200f;
    [SerializeField] float delay = 1f;
    [SerializeField] ParticleSystem steamLeft;
    [SerializeField] ParticleSystem steamRight;
    [SerializeField] AudioClip crushSound;
    AudioSource audi;
    int steerVal;
    
    void Start() {
        stopParticle();
        audi = GetComponent<AudioSource>();
        audi.clip = crushSound;
    }

    void Update()
    {
        transform.Translate(Vector3.forward*speedVal*Time.deltaTime);
        transform.Rotate(Vector3.up*steerVal*turnSpeed*Time.deltaTime);
        speedVal = speedVal + speedGain*Time.deltaTime;
        if(speedVal >= 25f){
            speedVal = 25f;
            speedGain = 0f;
        }
    }

    private void OnCollisionEnter(Collision other) {
        if(other.gameObject.CompareTag("Obstacle") || other.gameObject.CompareTag("Police")){        
                speedVal = 0f;
                speedGain = 0f;    
                turnSpeed = 0f;
                audi.Play();
                Invoke("LoadMenu",3f);
            }
        else if(other.gameObject.CompareTag("Finish")){
            //NextLevel();
            SceneManager.LoadScene("FinishMenu");
        }        
    }            
        
    public void Steer(int value){
        steerVal = value;

        if(value == 1){
            Invoke("playParticle",delay);
        }
        else if(value == -1){
            Invoke("playParticle",delay);  
        }
        else{
            Invoke("stopParticle",delay);  
        }
        
    }

    void playParticle(){
        steamLeft.Play();
        steamRight.Play();
    }

    void stopParticle(){
        steamLeft.Stop();
        steamRight.Stop();
    }
    
    void LoadMenu(){
        SceneManager.LoadScene("PauseMenu");
    }

    void NextLevel(){
        int nextIndex = SceneManager.GetActiveScene().buildIndex+1;
        SceneManager.LoadScene(nextIndex);
    }
}
