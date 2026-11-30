using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectGridSize : MonoBehaviour
{
    private Model model;


    
    private string keyInputsX = "";
    private string keyInputsY = "";
    private bool inputtingXValue = true;

    // [SerializeField] private TextMeshPro difficultySelect;
    // [SerializeField]private TextMeshPro recommendedGridSize;
    //
    [SerializeField] private TextMeshPro xText;
    [SerializeField] private TextMeshPro yText;
    [SerializeField] private TextMeshPro confirm;

    [SerializeField] private GameObject xCursor;
    [SerializeField] private GameObject yCursor;

    [SerializeField] private GameObject[] keypadButtons = new GameObject[9];

    [SerializeField] private GameObject enterButton;

    [SerializeField] private GameObject deleteButton;


    [SerializeField] private Camera mainCam;
    [SerializeField] private LayerMask clickable;


    private AudioManager _audioManager;
    
    private void Start()
    {
        _audioManager = AudioManager.Instance;
        model = Model.Instance;

        xCursor.SetActive(false);
        yCursor.SetActive(false);
    }

    void Update()
    {
        
        // Check if the left mouse button is clicked
        if (Input.GetMouseButtonDown(0))
        {
            // Create a ray from the screen point where the click occurred
            Vector2 mousePosition = mainCam.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, clickable);

            // Check if the ray hits any GameObjects on the specified layer
            if (hit.collider != null)
            {
                // Get the GameObject that was hit
                GameObject clickedObject = hit.collider.gameObject;

                // Now you can perform any actions with the clickedObject
                Debug.Log("Clicked on: " + clickedObject.name);

                
                if (inputtingXValue)
                {
                    if (clickedObject == deleteButton)
                    {
                        if (!string.IsNullOrEmpty(keyInputsX))
                        {
                            keyInputsX = keyInputsX.Substring(0, keyInputsX.Length - 1);
                        }
                    }
                    else
                    {
                        if (keypadButtons.Contains(clickedObject))
                        {
                            int index = Array.IndexOf(keypadButtons, clickedObject);
                            if (keyInputsX.Length <= 1)
                            {

                                keyInputsX += index.ToString();
                            }
                        }
                    }
                }
                else
                {
                    

                    if (clickedObject == deleteButton)                    {
                        if (!string.IsNullOrEmpty(keyInputsY))
                        {
                            keyInputsY = keyInputsY.Substring(0, keyInputsY.Length - 1);
                        }
                        else
                        {
                            inputtingXValue = true;
                            return;
                        }
                    }
                    else
                    {
                        if (keypadButtons.Contains(clickedObject))
                        {
                            int index = Array.IndexOf(keypadButtons, clickedObject);
                            if (keyInputsY.Length <= 1)
                            {
                                keyInputsY += index.ToString();
                            }
                            

                        }
                    }
                }
                
                if (clickedObject == enterButton && !string.IsNullOrEmpty(keyInputsX) && keyInputsX != "0"
                    && keyInputsY != "0" && keyInputsX != "00" && keyInputsY != "00")
                {
                    if (!inputtingXValue && !string.IsNullOrEmpty(keyInputsY))
                    {
                        Debug.Log("X: " + keyInputsX + ", Y: " + keyInputsY);
                        model.width = int.Parse(keyInputsX);
                        model.height = int.Parse(keyInputsY);
                        Debug.Log("Width: " + model.width + " height " + model.height);
                        Debug.Log("loading next scene");
                
                        confirm.text = "Loading...";

                        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                    }

                    inputtingXValue = false;
                }

                
            }
            
        }
        
        
        if (inputtingXValue)
        {
            xCursor.SetActive(true);
            yCursor.SetActive(false);
        }
        else
        {
            xCursor.SetActive(false);
            yCursor.SetActive(true);
        }
        // this.difficultySelect.text = "Enter grid size (X, Y)";
        // this.confirm.text = "Press Enter to confirm";
        // this.recommendedGridSize.text = "99x99 maximum";

        if (string.IsNullOrEmpty(keyInputsX))
        {
            xText.text = "(X, ";
            yText.text = "Y)";
        }
        else if (!inputtingXValue)
        {
            xText.text = "(" + keyInputsX + ", ";
            if (string.IsNullOrEmpty(keyInputsY))
            {
                yText.text = "Y)";
            }
            else
            {
                yText.text = keyInputsY + ")";
            }
        }
        else
        {
            xText.text = "(" + keyInputsX + ", ";
            yText.text = "Y)";
        }


        if (Input.GetKeyDown(KeyCode.Return) && !string.IsNullOrEmpty(keyInputsX) && keyInputsX != "0"
            && keyInputsY != "0" && keyInputsX != "00" && keyInputsY != "00")
        {
            if (!inputtingXValue && !string.IsNullOrEmpty(keyInputsY))
            {
                Debug.Log("X: " + keyInputsX + ", Y: " + keyInputsY);
                model.width = int.Parse(keyInputsX);
                model.height = int.Parse(keyInputsY);
                Debug.Log(model.width);
                Debug.Log(model.height);
                Debug.Log("Width: " + model.width + " height " + model.height);

                Debug.Log("loading next scene");
                
                confirm.text = "Loading...";
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }

            inputtingXValue = false;
        }
        



        if (inputtingXValue)
        {
            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                if (!string.IsNullOrEmpty(keyInputsX))
                {
                    keyInputsX = keyInputsX.Substring(0, keyInputsX.Length - 1);
                }
            }
            else
            {
                char key = Input.inputString.Length > 0 ? Input.inputString[0] : '\0';
                if (char.IsDigit(key) && keyInputsX.Length <= 1)
                {
                    keyInputsX += key;
                }
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                if (!string.IsNullOrEmpty(keyInputsY))
                {
                    keyInputsY = keyInputsY.Substring(0, keyInputsY.Length - 1);
                }
                else
                {
                    inputtingXValue = true;
                    return;
                }
            }
            else
            {
                char key = Input.inputString.Length > 0 ? Input.inputString[0] : '\0';
                // Check if the pressed key is a digit
                if (char.IsDigit(key))
                {
                    if (keyInputsY.Length <= 1)
                    {
                        keyInputsY += key;
                    }
                }
            }
        }

        if (keyInputsX == "")
        {
            xText.color = Color.yellow;
        }
        else
        {
            xText.color = Color.white;
        }

        if (keyInputsY == "")
        {
            yText.color = Color.yellow;
        }
        else
        {
            yText.color = Color.white;
        }


        // Check if any number key (0-9) was pressed
        for (int i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + i))
            {
                Debug.Log("Number " + i + " was pressed.");
                xText.text += i;
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            if (xText.text.Length >= 1)
            {
                xText.text = xText.text.Substring(0, xText.text.Length - 1);
            }

            if (yText.text.Length >= 1)
            {
                yText.text = yText.text.Substring(0, yText.text.Length - 1);
            }
            else
            {
                inputtingXValue = true;
            }
        }
    }
}