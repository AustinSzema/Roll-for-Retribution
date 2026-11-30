using System.Collections.Generic;
public class GamePiece
{
    public int row;
    public int col;
    public bool left = false;
    public bool right = false;
    public bool top = false;
    public bool bottom = false;
    public bool powered = false;
    public bool isPowerStation = false;
    public List<Edge> outEdges = new List<Edge>();

    
    
    public GamePiece(int row, int col)
    {
        this.row = row;
        this.col = col;
    }

    public List<GamePiece> Neighbors()
    {
        List<GamePiece> neighbors = new List<GamePiece>();
        foreach (Edge edge in outEdges)
        {
            neighbors.Add(edge.toNode);
        }
        return neighbors;
    }

    public void ConnectTo(GamePiece other)
    {
        if (other.row < row)
        {
            left = true;
            other.right = true;
        }
        else if (other.row > row)
        {
            right = true;
            other.left = true;
        }
        else if (other.col < col)
        {
            top = true;
            other.bottom = true;
        }
        else if (other.col > col)
        {
            bottom = true;
            other.top = true;
        }
    }
    


}