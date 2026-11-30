using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlinkCursor : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    private float count = 0f;
    
    
    private void Update()
    {
        count += Time.deltaTime;

        Debug.Log("aaaa");
        if (count >= 0.4)
        {
            count = 0;
            Debug.Log(spriteRenderer.enabled);

            spriteRenderer.enabled = !spriteRenderer.enabled;
        }
    }
}