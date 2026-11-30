using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class View : MonoBehaviour
{
    private Model model;

    [SerializeField] private GameObject cellPrefab;


    public List<List<GameObject>> cells = new List<List<GameObject>>();

    [SerializeField] private int cellScale = 200;
    
    private void GenerateRandomSeed()
    {
        if (model.usesRandomSeed)
        {
            model.randomSeed = Random.Range(1, 1000); // Generate a random seed if not provided
        }

        Random.InitState(model.randomSeed); // Initialize random seed

        model.GenerateBoard();
    }

    private void Start()
    {
        model = Model.Instance;
        GenerateRandomSeed();
        DrawBoard();
        if (!model.startSolved)
        {
            ShuffleBoard();
        }
    }


    private void DrawBoard()
    {
        GameObject parent = new GameObject("Cells");

        for (int i = 0; i < model.width; i++)
        {
            List<GameObject> row = new List<GameObject>();
            for (int j = 0; j < model.height; j++)
            {
                GameObject cell = Instantiate(cellPrefab);
                cell.name = "Cell" + "[" + i + "]" + "[" + j + "]";
                cell.transform.position = new Vector3(i * cellScale, 0, -j * cellScale); // set the cell's transform position equal to it's position on the board
                cell.transform.parent = parent.transform;
                cell.GetComponent<Cell>().row = i;
                cell.GetComponent<Cell>().col = j;
                row.Add(cell);
            }

            cells.Add(row);
        }
    }

    public void ShuffleBoard()
    {
        if (!model.theGameIsOver)
        {
            for (int i = 0; i < cells.Count; i++)
            {
                for (int j = 0; j < cells[i].Count; j++)
                {
                    Cell cell = cells[i][j].GetComponent<Cell>();
                    if (cell != null)
                    {
                        for (int numRotations = 0; numRotations < Random.Range(0, 4); numRotations++)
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
                        }
                    }
                }
            }


        }
    }


    private void Update()
    {
        int numPowered = 0;

        for (int i = 0; i < model.width; i++)
        {
            for (int j = 0; j < model.height; j++)
            {
                DrawCell(i, j, model.Bfs(model.board[model.powerRow][model.powerCol], model.board[i][j]));


                string debugMessage = "Cell " + i + ", " + j + " is powered? ";
                /*string messageColor = "<color=grey>";
                if (model.board[i][j].powered)
                {
                    messageColor = "<color=orange>";
                }
                Debug.Log(debugMessage + messageColor + model.board[i][j].powered + "</color>");*/

                if (model.board[i][j].powered)
                {
                    numPowered++;
                }
            }
        }

        if (numPowered == model.width * model.height)
        {
            model.theGameIsOver = true;
        }

    }

    void DrawCell(int row, int col, int dist)
    {
        GamePiece piece = Model.Instance.board[row][col];
        
        Cell cell = cells[row][col].GetComponent<Cell>();

        cell.ClearVisual();

        if (piece.powered)
        {
            cell.Power(true, dist);
        }
        else
        {
            cell.Power(false, dist);
        }


        if (piece.left)
        {
            cell.DrawLeft();
        }

        if (piece.right)
        {
            cell.DrawRight();
        }

        if (piece.top)
        {
            cell.DrawTop();
        }

        if (piece.bottom)
        {
            cell.DrawBottom();
        }

        if (piece.isPowerStation)
        {
            cell.DrawPowerStation();
        }
    }
}