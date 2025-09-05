using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCFollowPath : MonoBehaviour
{
    public Transform[] waypoints; // Array to store the waypoint nodes
    public float speed = 5f; // Speed of the car
    public float stoppingDistance = 0.5f; // Distance to consider waypoint reached

    private int currentWaypointIndex = 0; // Keeps track of the next waypoint

    void Update()
    {
        if (waypoints.Length == 0) return; // Exit if no waypoints are assigned

        Transform targetWaypoint = waypoints[currentWaypointIndex]; // Get current target waypoint
        Vector3 direction = (targetWaypoint.position - transform.position).normalized; // Calculate movement direction

        transform.position += direction * speed * Time.deltaTime; // Move NPC towards the waypoint
        transform.LookAt(targetWaypoint.position); // Rotate NPC to face the waypoint

        // Check if the NPC is close enough to the waypoint
        if (Vector3.Distance(transform.position, targetWaypoint.position) < stoppingDistance)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length; // Move to the next waypoint
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.CompareTag("Player")){
            speed = 0f;
        }
    }
}
