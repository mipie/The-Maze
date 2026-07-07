using UnityEngine;
using System.Collections.Generic;


public class GenerateMaze : MonoBehaviour
{
    private const int Width = 8;
    private const int Height = 8;
    private readonly Cell[,] _grid = new Cell[Width, Height];
    private Stack<Vector2Int> _visitedCells;
    
    [Header("Cell")]
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public GameObject ceilingPrefab;
    public float cellSize = 10f;
    public float wallHeight = 2f;
    public List<GameObject> collectiblePrefabs;
    private void Start()
    {
        _visitedCells = new Stack<Vector2Int>();
        for (var i = 0; i < Width; i++)
        {
            for (var j = 0; j < Height; j++)
            {
                _grid[i, j] = new Cell();
            }
        } 
        Dfs();
        SpawnMaze();
    }

    private void SpawnMaze()
    {
        for (var x = 0; x < Width; x++)
        {
            for (var y = 0; y < Height; y++)
            {
                var cell = _grid[x, y];
                var cellCenter = new Vector3(x * cellSize, 0, y * cellSize);
                // Placing the prefab using CellCenter
                
                // floor prefab
                Instantiate(floorPrefab, cellCenter, Quaternion.identity);
                
                // Instantiate(collectiblePrefabs[Random.Range(0, collectiblePrefabs.Count)], cellCenter, Quaternion.identity);
                
                // wall prefab
                if (cell.wallNorth)
                {
                    Instantiate(wallPrefab, cellCenter + new Vector3(0, 0, cellSize / 2), Quaternion.Euler(0, 0, 0));
                }

                if (cell.wallSouth)
                {
                    Instantiate(wallPrefab, cellCenter + new Vector3(0, 0, -cellSize / 2), Quaternion.Euler(0, 0, 0));
                }

                if (cell.wallEast)
                {
                    Instantiate(wallPrefab, cellCenter + new Vector3(cellSize / 2, 0, 0), Quaternion.Euler(0, 90, 0));
                }

                if (cell.wallWest)
                {
                    Instantiate(wallPrefab, cellCenter + new Vector3(-cellSize / 2, 0, 0), Quaternion.Euler(0, 90, 0));
                }
                
                // Ceiling Prefab
                Instantiate(ceilingPrefab, cellCenter + new Vector3(0, wallHeight, 0),  Quaternion.identity);
            }
        }
    }

    private void Dfs()
    {   
        var startPosition = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));
        _grid[startPosition.x, startPosition.y].visited = true;
        _visitedCells.Push(startPosition);
        
        while (_visitedCells.Count > 0)
        {
            var currentCell = _visitedCells.Peek();
            var nextCell = GetRandomUnvisitedNeighbor(currentCell.x, currentCell.y);
            if (nextCell != null)
            {
                // Destroy the wall and add to the stack as visited
                if (nextCell.Value.y > currentCell.y)
                {
                    _grid[currentCell.x, currentCell.y].wallNorth = false;
                    _grid[nextCell.Value.x, nextCell.Value.y].wallSouth = false;
                }

                if (nextCell.Value.y < currentCell.y)
                {
                    _grid[currentCell.x, currentCell.y].wallSouth = false;
                    _grid[nextCell.Value.x, nextCell.Value.y].wallNorth = false;
                }

                if (nextCell.Value.x > currentCell.x)
                {
                    _grid[currentCell.x, currentCell.y].wallEast = false;
                    _grid[nextCell.Value.x, nextCell.Value.y].wallWest = false;
                }

                if (nextCell.Value.x < currentCell.x)
                {
                    _grid[currentCell.x, currentCell.y].wallWest = false;
                    _grid[nextCell.Value.x, nextCell.Value.y].wallEast = false;
                }
                
                _grid[nextCell.Value.x, nextCell.Value.y].visited = true;
                _visitedCells.Push(nextCell.Value);
            }
            else
            {
                _visitedCells.Pop();
            }
        }
        
        
    }

    private Vector2Int? GetRandomUnvisitedNeighbor(int x, int y)
    {
        var neighbors = new List<Vector2Int>();

        if (y + 1 < Height && !_grid[x, y + 1].visited)
        {
            neighbors.Add(new Vector2Int(x, y+1));
        }
        
        if (y-1 >= 0 && !_grid[x, y-1].visited)
        {
            neighbors.Add(new Vector2Int(x, y-1));
        }
        
        if (x + 1 < Width && !_grid[x + 1, y].visited)
        {
            neighbors.Add(new Vector2Int(x+1, y));
        }
        
        if (x-1 >= 0 && !_grid[x-1, y].visited)
        {
            neighbors.Add(new Vector2Int(x-1, y));
        }

        if (neighbors.Count == 0)
        {
            return null;
        }
        
        return neighbors[Random.Range(0, neighbors.Count)];

    }
}
