using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine.AI;


public class GenerateMaze : MonoBehaviour
{
    private const int Width = 8;
    private const int Height = 8;
    private readonly Cell[,] _grid = new Cell[Width, Height];
    private Stack<Vector2Int> _visitedCells;
    private Vector2Int _playerSpawnCell;
    private Vector2Int _portalCell;
    
    [Header("Cell")]
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public GameObject ceilingPrefab;
    public float cellSize = 10f;
    public float wallHeight = 2f;
    public List<Vector2Int> occupiedCell;
    
    [Header("GameObjects Positions")]
    public GameObject playerPrefab;
    public GameObject finishPrefab;
    public GameObject enemyPrefab;
    public GameObject collectiblePrefab;
    
    [Header("AI Surface")]
    public NavMeshSurface navMeshSurface;
    
    private void Start()
    {
        PlayerPrefs.SetInt("Collectibles", 0);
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
        StartCoroutine(BakeAndSpawn());
        occupiedCell = new List<Vector2Int> {_playerSpawnCell, _portalCell} ;

    }

    private IEnumerator BakeAndSpawn()
    {
        SpawnPlayer();
        
        yield return null;
        // Premier bake
        navMeshSurface.enabled = true;
        navMeshSurface.BuildNavMesh();
    
        // Attend que les obstacles carvent
        yield return new WaitForSeconds(0.5f);
    
        // Deuxième bake avec les obstacles
        navMeshSurface.BuildNavMesh();
    
        yield return new WaitForSeconds(0.5f);
    
        SpawnPortal();
        SpawnEnemies();
        SpawnCollectible();
    }

    private Vector2Int GetRandomCell(List<Vector2Int> cellsOccupied)
    {
        Vector2Int cell;
        do
        {
            cell = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));
        } while (cellsOccupied.Contains(cell));

        return cell;
    }

    private void SpawnEnemies()
    {
        var cell1 = GetRandomCell(occupiedCell);
        occupiedCell.Add(cell1);
        
        var cell2 = GetRandomCell(occupiedCell);
        occupiedCell.Add(cell2);
        
        var cell3 = GetRandomCell(occupiedCell);
        occupiedCell.Add(cell3);
        
        Instantiate(enemyPrefab, new Vector3(cell1.x * cellSize, 0f, cell1.y * cellSize), Quaternion.identity);
        Instantiate(enemyPrefab, new Vector3(cell2.x * cellSize, 0f, cell2.y * cellSize), Quaternion.identity);
        Instantiate(enemyPrefab, new Vector3(cell3.x * cellSize, 0f, cell3.y * cellSize), Quaternion.identity);
    }
    private void SpawnPlayer()
    {
        _playerSpawnCell = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));
        var spawnPosition = new Vector3(_playerSpawnCell.x * cellSize, 0.5f, _playerSpawnCell.y * cellSize);
        playerPrefab.transform.position = spawnPosition;
        Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
    }

    private void SpawnPortal()
    {
        do
        {
            _portalCell = new Vector2Int(Random.Range(0, Width), Random.Range(0, Height));
        } while (_portalCell == _playerSpawnCell);
        var spawnPosition = new Vector3(_portalCell.x *cellSize, 0f, _portalCell.y *cellSize);
        Instantiate(finishPrefab, spawnPosition, Quaternion.identity);
    }

    private void SpawnCollectible()
    {
        var cell1 = GetRandomCell(occupiedCell);
        occupiedCell.Add(cell1);
        var cell2 = GetRandomCell(occupiedCell);
        occupiedCell.Add(cell2);
        var cell3 = GetRandomCell(occupiedCell);
        occupiedCell.Add(cell3);
        
        
        Instantiate(collectiblePrefab, new Vector3(cell1.x * cellSize, 0.13f, cell1.y * cellSize), Quaternion.identity);
        Instantiate(collectiblePrefab, new Vector3(cell2.x * cellSize, 0.13f, cell2.y * cellSize), Quaternion.identity);
        Instantiate(collectiblePrefab, new Vector3(cell3.x * cellSize, 0.13f, cell3.y * cellSize), Quaternion.identity);
        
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
                GameObject floor = Instantiate(floorPrefab, cellCenter, Quaternion.identity);
                // fix to allow the monster to move every floor
                floor.transform.localScale = new Vector3(1.05f, 1f, 1.05f);
                
                // wall prefab
                if (cell.wallNorth)
                {
                    GameObject wall = Instantiate(wallPrefab, cellCenter + new Vector3(0, 0, cellSize / 2), Quaternion.Euler(0, 0, 0));
                }

                if (cell.wallSouth)
                {
                    GameObject wall = Instantiate(wallPrefab, cellCenter + new Vector3(0, 0, -cellSize / 2), Quaternion.Euler(0, 0, 0));
                }

                if (cell.wallEast)
                {
                    GameObject wall = Instantiate(wallPrefab, cellCenter + new Vector3(cellSize / 2, 0, 0), Quaternion.Euler(0, 90, 0));
                }

                if (cell.wallWest)
                {
                    GameObject wall = Instantiate(wallPrefab, cellCenter + new Vector3(-cellSize / 2, 0, 0), Quaternion.Euler(0, 90, 0));
                }
                
                // Ceiling Prefab
                // Instantiate(ceilingPrefab, cellCenter + new Vector3(0, wallHeight, 0),  Quaternion.identity);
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
