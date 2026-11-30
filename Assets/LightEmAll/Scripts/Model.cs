using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Model : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    [HideInInspector] public int radius = 1;

    public int randomSeed = 0;

    [HideInInspector] public List<List<GamePiece>> board;
    [HideInInspector] public List<GamePiece> nodes;
    [HideInInspector] public List<Edge> mst;


    [HideInInspector] public int powerRow;
    [HideInInspector] public int powerCol;
    [HideInInspector] public bool theGameIsOver = false;
    [HideInInspector] public int score = 0;

    public enum PowerStationStartPosition
    {
        Center,
        Origin
    }
    
    [Tooltip("Select the start position of the Power Station.")]
    public PowerStationStartPosition powerStationStartPosition;

    [Tooltip("Indicates whether the puzzle starts solved.")]
    public bool startSolved = false;

    [Tooltip("Determines if a random seed is used.")]
    public bool usesRandomSeed = true;

    [Space] // Adds some space in the inspector for better organization

    // Singleton instance
    private static Model _instance;

    public static Model Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject singleton = new GameObject("Model");
                _instance = singleton.AddComponent<Model>();
            }

            return _instance;
        }
    }

    // Your existing variables here

    private void Awake()
    {
        Debug.Log("Awake Width: " + width + " height " + height);

        // Ensure only one instance of Model exists
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject); // Keep the instance persistent across scenes
        }

        SetPowerStationStartPosition();
        ResetScore();
    }

    public void ResetScore()
    {
        score = 0;
    }

    private void SetRadius()
    {
        int maxRadius = 0;
        switch (powerStationStartPosition)
        {
            case PowerStationStartPosition.Center:
                GamePiece
                    centerPiece = board[width / 2][height / 2]; // Assuming the center is at (width / 2, height / 2)

                // Calculate the maximum distance from the center to each cell on the board
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        GamePiece currentPiece = board[i][j];
                        int distance = Bfs(centerPiece, currentPiece);
                        if (distance > maxRadius)
                        {
                            maxRadius = distance;
                        }
                    }
                }

                // Set the radius to the maximum distance found
                radius = maxRadius;
                break;
            case PowerStationStartPosition.Origin:
                // Reset radius
                radius = 0;

                // Perform BFS from the origin to each cell on the board
                GamePiece origin = board[0][0];
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        GamePiece destination = board[i][j];
                        int distance = Bfs(origin, destination);
                        if (distance == -1)
                        {
                            // If any cell is unreachable, set radius to maximum
                            radius = Mathf.Max(radius, int.MaxValue);
                            return;
                        }

                        radius = Mathf.Max(radius, distance);
                    }
                }

                break;
        }
    }


    public void PrintBoard()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                GamePiece piece = board[i][j];
                //Debug.Log($"Cell [{i},{j}]: Left: {piece.left}, Right: {piece.right}, Top: {piece.top}, Bottom: {piece.bottom}");
            }
        }
    }

    public void GenerateBoard()
    {
        board = new List<List<GamePiece>>();
        nodes = new List<GamePiece>();
        mst = new List<Edge>();

        // Generate game board
        for (int i = 0; i < width; i++)
        {
            List<GamePiece> row = new List<GamePiece>();
            for (int j = 0; j < height; j++)
            {
                GamePiece piece = new GamePiece(i, j);
                row.Add(piece);
                nodes.Add(piece);
            }

            board.Add(row);
        }

        // Generate edges
        List<Edge> edges = new List<Edge>();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                GamePiece current = board[i][j];
                if (i > 0)
                {
                    edges.Add(new Edge(current, board[i - 1][j], Random.Range(1, 11)));
                }

                if (i < width - 1)
                {
                    edges.Add(new Edge(current, board[i + 1][j], Random.Range(1, 11)));
                }

                if (j > 0)
                {
                    edges.Add(new Edge(current, board[i][j - 1], Random.Range(1, 11)));
                }

                if (j < height - 1)
                {
                    edges.Add(new Edge(current, board[i][j + 1], Random.Range(1, 11)));
                }
            }
        }

        edges.Shuffle(); // Shuffle edges


        List<GamePiece> connected = new List<GamePiece>();
        connected.Add(board[0][0]);
        while (connected.Count < width * height)
        {
            Edge minEdge = null;
            int minWeight = int.MaxValue;
            foreach (Edge edge in edges)
            {
                if (connected.Contains(edge.fromNode) && !connected.Contains(edge.toNode))
                {
                    if (edge.weight < minWeight)
                    {
                        minWeight = edge.weight;
                        minEdge = edge;
                    }
                }
            }

            if (minEdge != null)
            {
                minEdge.fromNode.ConnectTo(minEdge.toNode);
                connected.Add(minEdge.toNode);
            }
            else
            {
                break;
            }
        }

        MakeEdges();
        SetRadius();
        LightUp();
        //PrintBoard();
    }

    public void SetPowerStationStartPosition()
    {
        switch (powerStationStartPosition)
        {
            case PowerStationStartPosition.Origin:
                powerRow = 0;
                powerCol = 0;
                break;
            case PowerStationStartPosition.Center:
                powerRow = Mathf.RoundToInt(height / 2);
                powerCol = Mathf.RoundToInt(width / 2);
                break;
        }
    }


    public void LightUp()
    {
        GamePiece powerStation = board[powerRow][powerCol];
        powerStation.isPowerStation = true;
        powerStation.powered = true;
        foreach (GamePiece gp in nodes)
        {
            gp.powered = Bfs(powerStation, gp) <= radius && Bfs(powerStation, gp) != -1;
            Debug.Log("gp powered " + gp.powered);
        }
    }


    public void MakeEdges()
    {
        foreach (List<GamePiece> row in board)
        {
            foreach (GamePiece gp in row)
            {
                gp.outEdges.Clear();
                int i = gp.row;
                int j = gp.col;
                if (gp.left && i > 0)
                {
                    if (board[i - 1][j].right)
                    {
                        gp.outEdges.Add(new Edge(gp, board[i - 1][j], 1));
                    }
                }

                if (gp.right && i < width - 1)
                {
                    if (board[i + 1][j].left)
                    {
                        gp.outEdges.Add(new Edge(gp, board[i + 1][j], 1));
                    }
                }

                if (gp.top && j > 0)
                {
                    if (board[i][j - 1].bottom)
                    {
                        gp.outEdges.Add(new Edge(gp, board[i][j - 1], 1));
                    }
                }

                if (gp.bottom && j < height - 1)
                {
                    if (board[i][j + 1].top)
                    {
                        gp.outEdges.Add(new Edge(gp, board[i][j + 1], 1));
                    }
                }
            }
        }
    }


    public int Bfs(GamePiece from, GamePiece to)
    {
        Queue<GamePiece> q = new Queue<GamePiece>();
        Dictionary<GamePiece, int> dist = new Dictionary<GamePiece, int>();
        dist[from] = 0;
        q.Enqueue(from);
        while (q.Count > 0)
        {
            GamePiece current = q.Dequeue();
            if (current == to)
            {
                return dist[current];
            }

            foreach (GamePiece neighbor in current.Neighbors())
            {
                if (!dist.ContainsKey(neighbor))
                {
                    dist[neighbor] = dist[current] + 1;
                    q.Enqueue(neighbor);
                }
            }
        }

        return -1;
    }
}