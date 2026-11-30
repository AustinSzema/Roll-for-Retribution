using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PulseImage : MonoBehaviour
{
    private float _originalXScale = 0.5f; // Idk why i have to do this hard coded
    private float _originalYScale = 0.5f;

    private float _pulseSpeed = 2.0f; // Speed of the pulsing
    private float _pulseMagnitude = 0.25f; // Magnitude of the pulsing

    private void OnEnable() // why tf is this running every frame but update isnt
    {

        // Calculate the scale factor using Time.time and the pulseSpeed
        float scaleX = Mathf.Abs(Mathf.Sin(Time.time * _pulseSpeed) * _pulseMagnitude) + 0.5f;
        float scaleY = Mathf.Abs(Mathf.Sin(Time.time * _pulseSpeed) * _pulseMagnitude) + 0.5f;
        transform.localScale = new Vector3(scaleX, scaleY, 1f);

    }
}