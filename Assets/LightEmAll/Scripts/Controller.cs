using UnityEngine.SceneManagement;
using System;
using Unity.VisualScripting;
using UnityEngine;

public class Controller : MonoBehaviour
{
    private Model model;

    [SerializeField] private LayerMask clickable;

    // Singleton instance
    private static Controller _instance;

    public static Controller Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject singleton = new GameObject("Controller");
                _instance = singleton.AddComponent<Controller>();
            }

            return _instance;
        }
    }

    private void Awake()
    {
        // Ensure only one instance of Controller exists
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject); // Keep the instance persistent across scenes
        }
    }

    private void Start()
    {
        model = Model.Instance;
    }

    private void Update()
    {
        // Check if the left mouse button is clicked
        if (Input.GetMouseButtonDown(0))
        {
            // Create a ray from the screen point where the click occurred
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, clickable);

            // Check if the ray hits any GameObjects on the specified layer
            if (hit.collider != null)
            {
                // Get the GameObject that was hit
                GameObject clickedObject = hit.collider.gameObject;

                // Now you can perform any actions with the clickedObject
                Debug.Log("Clicked on: " + clickedObject.name);

                MouseClicked(clickedObject);
            }
        }

        GamePiece powerStation = model.board[model.powerRow][model.powerCol];

        if (!model.theGameIsOver)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) && model.powerRow > 0)
            {
                if (!(powerStation.left && model.board[model.powerRow - 1][model.powerCol].right))
                {
                    return;
                }

                powerStation.isPowerStation = false;
                model.powerRow -= 1;
                powerStation = model.board[model.powerRow][model.powerCol];
                powerStation.isPowerStation = true;
                Debug.Log("left");

                model.score++;
                model.LightUp();
            }


            if (Input.GetKeyDown(KeyCode.RightArrow) && model.powerRow < model.width - 1)
            {
                if (!(powerStation.right && model.board[model.powerRow + 1][model.powerCol].left))
                {
                    return;
                }

                powerStation.isPowerStation = false;
                model.powerRow += 1;
                powerStation = model.board[model.powerRow][model.powerCol];
                powerStation.isPowerStation = true;
                model.score++;
                Debug.Log("right");

                model.LightUp();
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) && model.powerCol > 0)
            {
                if (!(powerStation.top && model.board[model.powerRow][model.powerCol - 1].bottom))
                {
                    return;
                }

                powerStation.isPowerStation = false;
                model.powerCol -= 1;
                powerStation = model.board[model.powerRow][model.powerCol];
                powerStation.isPowerStation = true;
                model.score++;
                Debug.Log("up");

                model.LightUp();
            }

            if (Input.GetKeyDown(KeyCode.DownArrow) && model.powerCol < model.height - 1)
            {
                if (!(powerStation.bottom && model.board[model.powerRow][model.powerCol + 1].top))
                {
                    return;
                }

                powerStation.isPowerStation = false;
                model.powerCol += 1;
                powerStation = model.board[model.powerRow][model.powerCol];
                powerStation.isPowerStation = true;
                model.score++;
                Debug.Log("down");

                model.LightUp();
            }
        }

        if (model.theGameIsOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }


    public void RestartGame()
    {
        Model.Instance.theGameIsOver = false;
        Model.Instance.ResetScore();
        View view = FindObjectOfType<View>();
        if (view != null)
        {
            view.ShuffleBoard();
        }
        if (SceneManager.GetActiveScene().buildIndex - 1 >= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex-1);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            // this code should never be reached but if we mess up the build settings it saves us
        }
    }
    
    private void MouseClicked(GameObject obj)
    {
        if (!model.theGameIsOver)
        {
            Cell cell = obj.GetComponent<Cell>();

            if (cell != null)
            {
                int row = cell.row;
                int col = cell.col;
                GamePiece gp = model.board[row][col];
                bool new_left = gp.top;
                bool new_right = gp.bottom;
                bool new_top = gp.right;
                bool new_bottom = gp.left;
                gp.left = new_left;
                gp.right = new_right;
                gp.top = new_top;
                gp.bottom = new_bottom;
                model.MakeEdges();
                model.LightUp();
                Debug.Log("mouse clciked");
                model.score++;
            }
        }
    }
}