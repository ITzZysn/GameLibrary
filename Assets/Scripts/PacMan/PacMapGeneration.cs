using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;


public class PacMapGeneration : MonoBehaviour
{
    private List<GameObject> generatedObjects = new();
    private Dictionary<TileID, GameObject> tilePrefabs = new();
    private TileID[,] map;
    private Tile[,] matrix = new Tile[20, 20];

    private void Awake()
    {
        Debug.Log("PacMapGeneration Awake");

        this.LoadTiles();
    }

    public (Tile[,], MoveableTile[]) CreateMap(Vector2 boardStartPosition, float blockLength)
    {
        this.GenerateIdMap();
        MoveableTile[] moveableTiles = this.GenerateTiles(boardStartPosition, blockLength);
        return (this.matrix, moveableTiles);
    }

    private void LoadTiles()
    {
        Debug.Log("LoadTiles started");

        GameObject[] prefabs = Resources.LoadAll<GameObject>("Tile");

        Debug.Log($"Found {prefabs.Length} prefabs");

        foreach (GameObject prefab in prefabs)
        {
            Debug.Log($"Checking {prefab.name}");

            Tile tile = prefab.GetComponent<Tile>();

            if (tile == null)
            {
                Debug.LogWarning($"{prefab.name} has no Tile component.");
                continue;
            }

            Debug.Log($"{prefab.name} -> {tile.ID}");

            this.tilePrefabs.Add(tile.ID, prefab);
        }
    }



    private void GenerateIdMap()
    {
        string[] layout =
        {
            "####################",
            "#..................#",
            "#.#..#.#####.#.:#..#",
            "#:####.#...#.####..#",
            "#..................#",
            "#.######....##.##..#",
            "#....#....R.#......#",
            "####.#..##G##..#####",
            "#.......#BOK#......#",
            "#.##..#.#####..##..#",
            "#.#.......F....#...#",
            "#.####.#####.####..#",
            "#........#...#.....#",
            "#.####.#####.#.#####",
            "#..................#",
            "#:##.###...###.##..#",
            "#....#.......#.....#",
            "#....#.#####.#.##.:#",
            "#........P.........#",
            "####################",

        };

        this.map = new TileID[20, 20];

        for (int y = 0; y < layout.Length; y++)
        {
            for (int x = 0; x < layout[y].Length; x++)
            {
                this.map[x, y] = layout[y][x] switch
                {
                    '#' => TileID.wall,
                    '.' => TileID.Pellet,
                    'P' => TileID.pacman,
                    'R' => TileID.redghost,
                    'B' => TileID.blueghost,
                    'O' => TileID.orangeghost,
                    'K' => TileID.pinkghost,
                    'G' => TileID.ghostwall,
                    'F' => TileID.fruit,
                    ':' => TileID.PowerPellet,

                    _ => throw new Exception(
                        $"Unknown map character '{layout[y][x]}' at ({x}, {y})"
                    )
                };
            }
        }
    }

    private MoveableTile[] GenerateTiles(Vector2 boardStartPosition, float blockLength)
    {
        List<MoveableTile> moveableTiles = new List<MoveableTile>();

        for (int x = 0; x < this.map.GetLength(0); x++)
        {
            for (int y = 0; y < this.map.GetLength(1); y++)
            {
                GameObject prefab;
                GameObject tileObject;
                Tile tile;

                TileID id = this.map[x, y];

                if (id == TileID.empty)
                {
                    continue;
                }

                prefab = this.tilePrefabs[id];

                tileObject = Instantiate(prefab);

                this.generatedObjects.Add(tileObject);

                tile = tileObject.GetComponent<Tile>();

                if (tile is MoveableTile moveableTile)
                {
                    moveableTiles.Add(moveableTile);

                    float moverate = 0.3f;

                    if (tile.ID == TileID.pacman)
                        moverate = 0.2f;

                    moveableTile.Initialize(
                        new Vector2Int(x, y),
                        boardStartPosition,
                        blockLength,
                        moverate
                    );
                }
                else
                {
                    tile.Initialize(
                        new Vector2Int(x, y),
                        boardStartPosition,
                        blockLength
                    );

                    this.matrix[x, y] = tile;
                }
            }
        }

        return moveableTiles.ToArray();
    }

    public void ClearMap()
    {
        foreach (GameObject obj in this.generatedObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        this.generatedObjects.Clear();
        this.matrix = new Tile[20, 20];
    }

}