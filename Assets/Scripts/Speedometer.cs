using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Speedometer : MonoBehaviour
{
    [SerializeField] private TMP_Text velText;
    Car car;
    
    void Start()
    {
        car = FindAnyObjectByType<Car>();
    }

    void Update()
    {
        velText.text = Mathf.FloorToInt(car.speedVal).ToString();    
    }
}
