using UnityEngine;
using UnityEngine.Tilemaps;

public class TileGrid : MonoBehaviour
{

    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap destroyTilemap;

    [SerializeField] private TileBase wallTile;

    [SerializeField] private int width = 20;
    [SerializeField] private int height = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateMap();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GenerateMap()
    {
        destroyTilemap.ClearAllTiles();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector3Int tilePos = new Vector3Int(i- width/2, j - height/2, 0);
                bool random = Random.value < 0.5f;
                if (random) destroyTilemap.SetTile(tilePos, wallTile);
            }
        }
    }
}
