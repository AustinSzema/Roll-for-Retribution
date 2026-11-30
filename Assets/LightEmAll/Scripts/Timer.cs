using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    private float startTime;
    private bool timerRunning;

    private Model model;


    private void Awake()
    {
        model = Model.Instance;
    }

    void Start()
    {
        StartTimer();
    }

    void Update()
    {
        if (timerRunning)
        {
            float timeElapsed = Time.time - startTime;
            UpdateTimerDisplay(timeElapsed);
        }

        if (model.theGameIsOver)
        {
            StopTimer();
        }
    }

    public void StartTimer()
    {
        startTime = Time.time;
        timerRunning = true;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    public void ResetTimer()
    {
        startTime = Time.time;
    }

    void UpdateTimerDisplay(float timeElapsed)
    {
        float hours = Mathf.FloorToInt(timeElapsed / 3600);
        float minutes = Mathf.FloorToInt((timeElapsed % 3600) / 60);
        float seconds = Mathf.FloorToInt(timeElapsed % 60);
        float milliseconds = (timeElapsed * 1000) % 1000;

        string timeString = string.Format("{0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);

        timerText.text = timeString;
    }
}