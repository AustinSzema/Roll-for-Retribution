using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    private Model model;

    [SerializeField] private TextMeshProUGUI scoreText;
    
    private void Awake()
    {
        model = Model.Instance;
    }

    private void UpdateScoreText()
    {
        scoreText.text = "Score: " + model.score;
    }
    
    // Update is called once per frame
    void Update()
    {
        UpdateScoreText();
    }
}
