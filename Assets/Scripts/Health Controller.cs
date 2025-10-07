using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    public Slider slider;
    private int sliderValue = 5;

    void Start()
    {
        slider.value = sliderValue;
    }

    void Update()
    {
        if (slider.value <= 0)
        {
            Debug.Log("Game Over");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Medicine"))
        {
            Debug.Log("Enemy");
            sliderValue--;
            slider.value = sliderValue;

            if (sliderValue <= 0)
            {
                Debug.Log("Game Over");
            }
        }
    }
}