using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreTable : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText; 
    [SerializeField] public int scoreMultiplier;
    public float score;

    void Update()
    {
        score += scoreMultiplier * Time.deltaTime;
        scoreText.text = Mathf.FloorToInt(score).ToString();
    }
   
}