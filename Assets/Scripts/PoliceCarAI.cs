using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PoliceCarAI : MonoBehaviour
{
    public Transform target; // Assign your player's car in the Inspector
    private NavMeshAgent agent;
    private bool isStopped = false;
    [SerializeField] float speedGain = 1f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (target != null)
        {
            agent.SetDestination(target.position);
        }
    }

    void Update()
    {
        if (!isStopped && target != null)
        {
            agent.SetDestination(target.position);
        }
        agent.speed += speedGain*Time.deltaTime;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Player"))
        {
            agent.isStopped = true;
            isStopped = true;
        }
    }
}


