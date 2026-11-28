using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    [SerializeField] private GameObject tile;

    private GameObject[][] tiles;

    private int width = 200;
    private int height = 200;

    private float step = 1f;
    private int startLoc = 5;
    
    void Start()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                GameObject newTile = Instantiate(tile, transform);
                newTile.name = $"Tile ({i}, {j})";
                float xPos = i * step + startLoc;
                float yPos = j * step + startLoc;
                newTile.transform.position = new Vector3(xPos, 0f, yPos);
                newTile.GetComponent<Tile>().SetHeight(Mathf.PerlinNoise(i / 10f, j / 10f) * 10);
            }   
        }
        
    }
}
