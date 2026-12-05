using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using TMPro;
using Unity.VisualScripting;

public class TileGrid : MonoBehaviour
{

    [Header("Level Parameters")]
    [SerializeField] private int antAmnt = 1;
    [SerializeField] private int foodAmnt = 3;
    [SerializeField] private int holeAmnt = 4;
    [SerializeField] private float secondsPerRun = 15.0f;

    [Header("Generation Parameters")]
    [SerializeField] private float minimumHoleDistance = 5.0f;
    [SerializeField] private float maxHoleGenerationAttempts = 30;
    [SerializeField] private int averageHoleSize = 5;

    [Header("Objects")]
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap destroyTilemap;
    [SerializeField] private TileBase wallTile;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Prefabs")]
    [SerializeField] private GameObject antPrefab;
    [SerializeField] private GameObject fruitPrefab;

    [Header("Grid Parameters")]
    [SerializeField] private int width = 20;
    [SerializeField] private int height = 20;


    private List<Ant> ants = new List<Ant>();
    private List<Fruit> fruits = new List<Fruit>();
    private List<Vector3Int> holeCenters = new List<Vector3Int>();

    private int fruitsEaten = 0;

    private float timeLeft = 0;

    private bool timerRunning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetRun();
    }

    private void ResetRun()
    {

        fruitsEaten = 0;

        ants = new List<Ant>();
        fruits = new List<Fruit>();
        holeCenters = new List<Vector3Int>();

        GenerateMap();
        GenerateHoles();
        PlaceObjects();

        timeLeft = secondsPerRun;
        timerRunning = true;

    }

    private void Update()
    {
        if (!timerRunning) return;

        timeLeft = Mathf.Max(timeLeft -Time.unscaledDeltaTime,0.0f);

        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        int milliseconds = Mathf.FloorToInt((timeLeft * 100f) % 100f);

        timerText.text = $"{minutes:00}:{seconds:00}:{milliseconds:00}";

        if (timeLeft <= 0) EndRun();

    }

    private void PlaceObjects()
    {

        int trueAntAmnt = antAmnt;
        int trueFoodAmnt = foodAmnt;

        if (antAmnt + foodAmnt > holeAmnt)
        {
            Debug.Log("Warning: There are not enough holes to place all ants and fruits!");

            if (antAmnt < foodAmnt)
            {
                float antFoodRatio = antAmnt / foodAmnt;

                trueAntAmnt = holeAmnt * (int)antFoodRatio;
                trueFoodAmnt = holeAmnt * (1 - (int)antFoodRatio);
            }
            else {
                float antFoodRatio = foodAmnt / antAmnt;

                trueFoodAmnt = holeAmnt * (int)antFoodRatio;
                trueAntAmnt = holeAmnt * (1 - (int)antFoodRatio);
            }

        }

        int holesFilled = 0;

        for (int i = 0; i < trueAntAmnt; i++)
        {
            GameObject newAnt = Instantiate(antPrefab);
            
            newAnt.transform.position = grid.GetCellCenterWorld(holeCenters[holesFilled]);

            Ant ant = newAnt.GetComponent<Ant>();
            ants.Add(ant);

            holesFilled++;
        }

        for (int i = 0; i < trueFoodAmnt; i++)
        {
            GameObject newFood = Instantiate(fruitPrefab);

            newFood.transform.position = grid.GetCellCenterWorld(holeCenters[holesFilled]);

            Fruit fruit = newFood.GetComponent<Fruit>();
            fruits.Add(fruit);

            holesFilled++;
        }


        foreach (Fruit fruit in fruits)
        {
            fruit.FruitEaten += EatFruit;
        }


    }


    private void GenerateMap()
    {
        destroyTilemap.ClearAllTiles();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector3Int tilePos = new Vector3Int(i- width/2, j - height/2, 0);
                destroyTilemap.SetTile(tilePos, wallTile);
            }
        }
    }


    private void GenerateHoles()
    {
        int attempts = -1;
        int holeCount = 0;

        while (holeCount < holeAmnt && attempts < maxHoleGenerationAttempts) {

            attempts++;

            Vector3Int randomPosition = Vector3Int.RoundToInt(new Vector2(Random.Range(0,width) - width /2, (Random.Range(0, height) - height /2)));
            if (!CheckValidHolePosition(randomPosition)) continue;

            holeCenters.Add(randomPosition);

            CreateNaturalHole(
            new Vector3Int(
                Mathf.RoundToInt(randomPosition.x),
                Mathf.RoundToInt(randomPosition.y),
                0
            )
            );

            holeCount++; 

        }

        if (holeCount < holeAmnt) Debug.Log("Warning: Not enough holes could be generated: " + holeCount + "actually generated / " + holeAmnt + " needed ");

        holeAmnt = holeCount;
    }

    // Checks if hole can be placed based on position from all other holes
    private bool CheckValidHolePosition(Vector3Int newPos)
    {

        foreach (Vector3Int holePos in holeCenters)
        {
            if (Vector3Int.Distance(newPos, holePos) < minimumHoleDistance) return false;
        }

        return true;
    }


    private void CreateNaturalHole(Vector3Int center)
    {
        HashSet<Vector3Int> holeTiles = new HashSet<Vector3Int>();
        List<Vector3Int> growthTiles = new List<Vector3Int>();

        holeTiles.Add(center);
        growthTiles.Add(center);

        int targetSize = Mathf.Max(1, averageHoleSize);

        while (holeTiles.Count < targetSize && growthTiles.Count > 0)
        {
            // Pick a random tile near the current edge of the hole
            int randomIndex = Random.Range(0, growthTiles.Count);
            Vector3Int currentTile = growthTiles[randomIndex];

            growthTiles.RemoveAt(randomIndex);

            Vector3Int[] directions =
            {
            Vector3Int.up,
            Vector3Int.down,
            Vector3Int.left,
            Vector3Int.right
        };

            // Shuffle the directions slightly
            for (int i = 0; i < directions.Length; i++)
            {
                int randomDirection = Random.Range(i, directions.Length);

                Vector3Int temporary = directions[i];
                directions[i] = directions[randomDirection];
                directions[randomDirection] = temporary;
            }

            foreach (Vector3Int direction in directions)
            {
                if (holeTiles.Count >= targetSize)
                    break;

                Vector3Int nextTile = currentTile + direction;

                // Keep the hole inside the map
                int x = nextTile.x + width / 2;
                int y = nextTile.y + height / 2;

                if (x <= 0 || x >= width - 1 ||
                    y <= 0 || y >= height - 1)
                {
                    continue;
                }

                if (holeTiles.Contains(nextTile))
                    continue;

                // Occasionally skip a tile, producing an irregular outline
                if (Random.value < 0.15f)
                    continue;

                holeTiles.Add(nextTile);
                growthTiles.Add(nextTile);
            }
        }

        // Remove the generated hole tiles from the wall tilemap
        foreach (Vector3Int tile in holeTiles)
        {
            destroyTilemap.SetTile(tile, null);
        }
    }


    private void EatFruit(Fruit fruit)
    {

        fruits.Remove(fruit);

        fruit.FruitEaten -= EatFruit;
        Destroy(fruit.gameObject);

        fruitsEaten++;

        if (fruits.Count <= 0) { fruits.Clear(); EndRun(); }
    }

    private void EndRun()
    {

        timerRunning = false;

        foreach (Ant ant in ants)
        {
            ant.SetFinalScore(foodAmnt, fruitsEaten, antAmnt);
            Destroy(ant.gameObject);
        }


        foreach (Fruit fruit in fruits)
        {
            Destroy(fruit.gameObject);
        }

        fruits.Clear();
        ants.Clear();
        ResetRun();

    }

}
