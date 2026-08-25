using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;


public class PacMapGeneration: MonoBehaviour
{
    private Dictionary<TileID, GameObject> tilePrefabs = new();
    private TileID[,] map;
    private Tile[,] matrix = new Tile[10,20];

    private void Awake()
    {
        Debug.Log("PacMapGeneration Awake");

        this.LoadTiles();
    }

    public (Tile[,], Vector2Int[]) CreateMap(Vector2 boardStartPosition, float blockLength)
    {
        this.GenerateIdMap();
        Vector2Int[] pacmanPosition = this.GenerateTiles(boardStartPosition, blockLength);
        return (this.matrix, pacmanPosition);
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
        this.map = new TileID[10, 20]
        {
            // y = 0
            {
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall
            },

            // y = 1
            {
                TileID.wall, TileID.empty, TileID.empty, TileID.empty, TileID.empty,
                TileID.empty, TileID.empty, TileID.empty, TileID.empty, TileID.pacman,
                TileID.empty, TileID.empty, TileID.empty, TileID.empty, TileID.empty,
                TileID.empty, TileID.empty, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 2
            {
                TileID.wall, TileID.empty, TileID.wall, TileID.wall, TileID.wall,
                TileID.empty, TileID.wall, TileID.empty, TileID.empty, TileID.empty,
                TileID.empty, TileID.empty, TileID.wall, TileID.empty, TileID.wall,
                TileID.wall, TileID.wall, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 3
            {
                TileID.wall, TileID.empty, TileID.wall, TileID.empty, TileID.empty,
                TileID.empty, TileID.wall, TileID.empty, TileID.wall, TileID.wall,
                TileID.wall, TileID.empty, TileID.wall, TileID.empty, TileID.empty,
                TileID.empty, TileID.wall, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 4
            {
                TileID.wall, TileID.empty, TileID.wall, TileID.empty, TileID.wall,
                TileID.empty, TileID.empty, TileID.empty, TileID.empty, TileID.empty,
                TileID.empty, TileID.empty, TileID.empty, TileID.empty, TileID.wall,
                TileID.empty, TileID.wall, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 5
            {
                TileID.wall, TileID.empty, TileID.empty, TileID.empty, TileID.wall,
                TileID.empty, TileID.empty, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.empty, TileID.empty, TileID.wall,
                TileID.empty, TileID.empty, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 6 — top of ghost room
            {
                TileID.wall, TileID.empty, TileID.wall, TileID.empty, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.empty, TileID.wall, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 7 — 4 ghosts
            {
                TileID.wall, TileID.empty, TileID.wall, TileID.empty, TileID.empty,
                TileID.empty, TileID.empty, TileID.ghostwall, TileID.blueghost, TileID.redghost,
                TileID.orangeghost, TileID.pinkghost, TileID.ghostwall, TileID.empty, TileID.empty,
                TileID.empty, TileID.wall, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 8 — bottom of ghost room
            {
                TileID.wall, TileID.empty, TileID.wall, TileID.empty, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.empty, TileID.wall, TileID.empty, TileID.empty, TileID.wall
            },

            // y = 9
            {
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall,
                TileID.wall, TileID.wall, TileID.wall, TileID.wall, TileID.wall
            }
        };

    }

    private Vector2Int[] GenerateTiles(Vector2 boardStartPosition, float blockLength)
    {
        List<Vector2Int> moveableTiles = new List<Vector2Int>();

        for (int x = 0; x < this.map.GetLength(0); x++)
        {
            for (int y = 0; y < this.map.GetLength(1); y++)
            {
                GameObject prefab;
                GameObject tileObject;
                Tile tile;
                MoveableTile moveabletile;

                TileID id = this.map[x, y];

                if(id == TileID.empty)
                {
                    continue;
                }

                prefab = this.tilePrefabs[id];

                tileObject = Instantiate(prefab);

                tile = tileObject.GetComponent<Tile>();

                switch (id)
                {
                    case TileID.pacman:
                        moveableTiles.Add(new (x, y));

                        moveabletile = tile as MoveableTile;
                        moveabletile.Initialize(new Vector2Int(x, y), boardStartPosition, blockLength);
                        break;

                    case TileID.redghost:
                        moveableTiles.Add(new(x, y));

                        moveabletile = tile as MoveableTile;
                        moveabletile.Initialize(new Vector2Int(x, y), boardStartPosition, blockLength);
                        break;

                    case TileID.blueghost:
                        moveableTiles.Add(new(x, y));

                        moveabletile = tile as MoveableTile;
                        moveabletile.Initialize(new Vector2Int(x, y), boardStartPosition, blockLength);
                        break;

                    case TileID.orangeghost:
                        moveableTiles.Add(new(x, y));

                        moveabletile = tile as MoveableTile;
                        moveabletile.Initialize(new Vector2Int(x, y), boardStartPosition, blockLength);
                        break;

                    case TileID.pinkghost:
                        moveableTiles.Add(new(x, y));

                        moveabletile = tile as MoveableTile;
                        moveabletile.Initialize(new Vector2Int(x, y), boardStartPosition, blockLength);
                        break;

                    default:
                        tile.Initialize(new Vector2Int(x, y), boardStartPosition, blockLength);
                        break;
                }

                this.matrix[x, y] = tile;
            }
        }

        return moveableTiles.ToArray();

    }

}

