public class Edge
{
    public GamePiece fromNode;
    public GamePiece toNode;
    public int weight;

    public Edge(GamePiece fromNode, GamePiece toNode, int weight)
    {
        this.fromNode = fromNode;
        this.toNode = toNode;
        this.weight = weight;
    }
}