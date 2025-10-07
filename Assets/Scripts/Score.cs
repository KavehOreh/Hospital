using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class Score : MonoBehaviour
{
    public TextMeshProUGUI ScoreText;
    private GameObject[] sweets;
    private int sweet;
    private int maxSweet = 12;
    public GameObject FinishScreen;


    void Start()
    {
        sweet = 0;
        ScoreText.text = sweet.ToString();
        FinishScreen.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Sweet"))
        {
            sweet++;
            Destroy(other.gameObject);
            ScoreText.text = sweet.ToString();
        }

        if (other.gameObject.CompareTag("Home"))
        {
            Debug.Log("Home");
            if (sweet == maxSweet)
            { 
                FinishScreen.SetActive(true);
            }

        }
    }
}