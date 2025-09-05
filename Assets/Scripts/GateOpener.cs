using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateOpener : MonoBehaviour
{
    [SerializeField] ParticleSystem particle;
    MeshRenderer meshRend;
    BoxCollider boxCollider;
    ScoreTable scoreTable;
    void Start()
    {
        meshRend = GetComponent<MeshRenderer>();
        scoreTable = FindAnyObjectByType<ScoreTable>();
        boxCollider = GetComponent<BoxCollider>();

        if(meshRend != null && boxCollider != null){
            meshRend.enabled = false;
            boxCollider.enabled = false;
        } 
        
    }

    void Update()
    {
        if(scoreTable.score>75f){
            meshRend.enabled = true;
            boxCollider.enabled = true;
            particle.Play();
            Debug.Log("The Portal is open");
        }
    }
}
