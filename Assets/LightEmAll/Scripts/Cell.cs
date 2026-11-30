using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{
    [HideInInspector] public int row;
    [HideInInspector] public int col;
    
    [SerializeField] private GameObject left;
    [SerializeField] private GameObject right;
    [SerializeField] private GameObject top;
    [SerializeField] private GameObject bottom;
    [SerializeField] private GameObject leftDoor;
    [SerializeField] private GameObject rightDoor;
    [SerializeField] private GameObject topDoor;
    [SerializeField] private GameObject bottomDoor;

    [SerializeField] private GameObject powerStation;

    private GameObject[] wires = new GameObject[4];

    [SerializeField] private Color poweredColor = Color.yellow;
    [SerializeField] private Color unpoweredColor = Color.grey;
    [SerializeField] private Color fadeColor = Color.red; // New property for fade color

    private void Start()
    {
        // Assign the SpriteRenderers of the left, right, top, and bottom GameObjects to the corresponding elements in the array
        wires[0] = left;
        wires[1] = right;
        wires[2] = top;
        wires[3] = bottom;
    }
    
    public void Power(bool powered, int dist)
    {
        if (powered)
        {
            if (dist != -1 && dist != 0)
            {
                // Calculate the color based on distance
                float redFactor = Mathf.Clamp01((float)dist / Model.Instance.radius);
                poweredColor = Color.Lerp(Color.yellow, fadeColor, redFactor);
            }
            else
            {
                // Use the original powered color if distance is -1 or 0
                poweredColor = Color.yellow; // You can change this to any default color you prefer
            }
            foreach (GameObject wire in wires)
            {
                wire.GetComponent<SpriteRenderer>().color = poweredColor;
            }
        }
        else
        {
            foreach (GameObject wire in wires)
            {
                wire.GetComponent<SpriteRenderer>().color = unpoweredColor;
            }
        }
    }



    public void ClearVisual()
    {
        wires[0] = left;
        wires[1] = right;
        wires[2] = top;
        wires[3] = bottom;
        foreach (GameObject wire in wires)
        {
            wire.SetActive(false);
        }
        powerStation.SetActive(false);
    }

    public void DrawLeft()
    {
        left.SetActive(true);
        leftDoor.SetActive(false);
    }
    
    public void DrawRight()
    {
        right.SetActive(true);
        rightDoor.SetActive(false);
    }

    public void DrawTop()
    {
        top.SetActive(true);
        topDoor.SetActive(false);
    }

    public void DrawBottom()
    {
        bottom.SetActive(true);
        bottomDoor.SetActive(false);
    }
    

    public void DrawPowerStation()
    {
        powerStation.SetActive(true);
    }

    // Properties to allow controlling colors from the Unity Inspector
    public Color PoweredColor
    {
        get { return poweredColor; }
        set { poweredColor = value; }
    }

    public Color UnpoweredColor
    {
        get { return unpoweredColor; }
        set { unpoweredColor = value; }
    }

    public Color FadeColor
    {
        get { return fadeColor; }
        set { fadeColor = value; }
    }
}
