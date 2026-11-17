using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class FarmGrid : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("Size Parameters")]
    [SerializeField] private int width;
    [SerializeField] private int height;

    [Header("Spawning Parameters")]
    [SerializeField] private int fruitAmount;
    [SerializeField] private int antAmount;


    private List<List<Tile>> tileGrid;

    void Start()
    {

        tileGrid = new List<List<Tile>>();

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Tile tile = new Tile();
                tile.coordinate = new Vector2(i, j);
                tile.blockedByDirt = true;

                tileGrid[i][j] = tile;
                
            }
        }

        print(tileGrid);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
