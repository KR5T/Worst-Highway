using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoliceSiren : MonoBehaviour
{
    public Transform player; // Assign the player's car in the Inspector
    private AudioSource sirenAudio;
    public float maxHearingDistance = 50f; // Maximum distance to hear the siren

    void Start()
    {
        sirenAudio = GetComponent<AudioSource>();
        sirenAudio.loop = true;
        if (!sirenAudio.isPlaying)
            sirenAudio.Play();
    }

    void Update()
    {
        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            float volume = Mathf.Clamp01(1 - (distance / maxHearingDistance)); // Closer = louder
            sirenAudio.volume = Mathf.Lerp(0, 0.3f, volume); // Scale volume between 0 and 0.1
        }
    }
}

