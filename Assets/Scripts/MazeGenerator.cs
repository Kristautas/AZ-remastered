using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Numerics;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;
using Vector3 = UnityEngine.Vector3;

public class MazeGenerator : MonoBehaviour
{
    [SerializeField] private MazeCell mazeCellPrefab;

    [SerializeField] private Camera mainCamera;

    [SerializeField] private int width;

    [SerializeField] private int height;
    
    [SerializeField] private Transform mazeParent; // new optional field

    private MazeCell[,] _mazeGrid;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        width = Random.Range(3, 20);
        height = Random.Range(3, 20);
        
        _mazeGrid = new MazeCell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                _mazeGrid[x, y] = Instantiate(mazeCellPrefab, new Vector3(x, y, 0), Quaternion.identity);
            }
        }

        GenerateMaze(null, _mazeGrid[width / 2, height / 2]);
        // RandomizeClearings();

        AdjustCamera();
    }

    private void AdjustCamera()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            Debug.Log("No camera with tag MainCamera found");
            return;
        }

        Vector3 mazeCenter = new Vector3((width) * 0.5f, (height) * 0.5f, -10f);
        mainCamera.transform.position = mazeCenter;

        // var ppc = mainCamera.GetComponent<UnityEngine.U2D.PixelPerfectCamera>;

        if (mainCamera.orthographic)
        {
            float mazeWidth = width;
            float mazeHeight = height;
        
            float padding = 1.5f;
        
            float targetOrthoSize = Mathf.Max(mazeWidth, mazeHeight) * 0.5f + padding;
        
            float aspectRatioScreen = (float)Screen.width / Screen.height;
            float aspectRatioMaze = mazeWidth / mazeHeight;
        
            if (aspectRatioScreen > aspectRatioMaze)
            {
                mainCamera.orthographicSize = (mazeHeight * 0.5f) + padding;
            }
            else
            {
                mainCamera.orthographicSize = (mazeWidth * 0.5f) + padding / aspectRatioScreen;
            }
        }
    }
    private void GenerateMaze(MazeCell previousCell, MazeCell currentCell)
    {
        currentCell.Visit();
        ClearWalls(previousCell, currentCell);

        MazeCell nextCell;

        do
        {
            nextCell = GetNextUnvisitedCell(currentCell);

            if (nextCell != null)
            {
                GenerateMaze(currentCell, nextCell);
            }
        } while (nextCell != null);
    }

    private MazeCell GetNextUnvisitedCell(MazeCell currentCell)
    {
        var unvisitedCells = GetUnvisitedCells(currentCell);

        return unvisitedCells.OrderBy(_ => Random.Range(1, 10)).FirstOrDefault();
    }

    private IEnumerable<MazeCell> GetUnvisitedCells(MazeCell currentCell)
    {
        int x = (int)currentCell.transform.position.x;
        int y = (int)currentCell.transform.position.y;

        if (x + 1 < width)
        {
            var cellToRight = _mazeGrid[x + 1, y];
            
            if (cellToRight.isVisited == false)
            {
                yield return cellToRight;
            }
        }

        if (x - 1 > -1)
        {
            var cellToLeft = _mazeGrid[x - 1, y];

            if (cellToLeft.isVisited == false)
            {
                yield return cellToLeft;
            }
        }
        if (y + 1 < height)
        {
            var cellToTop = _mazeGrid[x, y + 1];
            
            if (cellToTop.isVisited == false)
            {
                yield return cellToTop;
            }
        }

        if (y - 1 > -1)
        {
            var cellToBottom = _mazeGrid[x, y - 1];
            
            if (cellToBottom.isVisited == false)
            {
                yield return cellToBottom;
            }
        }
    }

    private void ClearWalls(MazeCell previousCell, MazeCell currentCell)
    {
        if (previousCell == null) return;
        if (previousCell.transform.position.x < currentCell.transform.position.x)
        {
            previousCell.clearRightWall();
            currentCell.clearLeftWall();

            previousCell.hasRightWall = false;
            currentCell.hasLeftWall = false;
            return;
        }
        if (previousCell.transform.position.x > currentCell.transform.position.x)
        {
            previousCell.clearLeftWall();
            currentCell.clearRightWall();
            
            previousCell.hasLeftWall = false;
            currentCell.hasRightWall = false;
            return;
        }
        if (previousCell.transform.position.y > currentCell.transform.position.y)
        {
            previousCell.clearBottomWall();
            currentCell.clearTopWall();
            
            previousCell.hasBottomWall = false;
            currentCell.hasTopWall = false;
            return;
        }
        if (previousCell.transform.position.y < currentCell.transform.position.y)
        {
            previousCell.clearTopWall();
            currentCell.clearBottomWall();
            
            previousCell.hasTopWall = false;
            currentCell.hasBottomWall = false;
            return;
        }
    }

    private void RandomizeClearings()
    {
        int maxCount = ((width - 2) * (height - 2));
        int count = Mathf.Min((width + height - 2) / 3, maxCount);
        Debug.Log(count);
        HashSet<Vector2Int> clearingCoordinates = new HashSet<Vector2Int>();

        while (clearingCoordinates.Count < count)
        {
            int x = Random.Range(1, width - 1);
            int y = Random.Range(1, height - 1);

            clearingCoordinates.Add(new Vector2Int(x, y));
        }

        RemoveClearingWalls(clearingCoordinates);
    }

    private void RemoveClearingWalls(HashSet<Vector2Int> clearingCoordinates)
    {
        foreach (var coordinates in clearingCoordinates)
        {
            MazeCell currentCell = _mazeGrid[coordinates.x, coordinates.y];
            
            var wallsMissing = 0;
            
            if (!currentCell.hasLeftWall) wallsMissing++;
            if (!currentCell.hasRightWall) wallsMissing++;
            if (!currentCell.hasTopWall) wallsMissing++;
            if (!currentCell.hasBottomWall) wallsMissing++;
            
            Debug.Log("Missing count: " + wallsMissing);
            
            if (wallsMissing <= 2)
            {
                Debug.Log(coordinates.x + "; " + coordinates.y);
                var cellToLeft = _mazeGrid[coordinates.x - 1, coordinates.y];
                var cellToRight = _mazeGrid[coordinates.x + 1, coordinates.y];
                var cellToTop = _mazeGrid[coordinates.x, coordinates.y + 1];
                var cellToBottom = _mazeGrid[coordinates.x, coordinates.y - 1];
                            
                currentCell.clearLeftWall();
                currentCell.clearRightWall();
                currentCell.clearTopWall();
                currentCell.clearBottomWall();
                
                cellToLeft.clearRightWall();
                cellToRight.clearLeftWall();
                cellToTop.clearBottomWall();
                cellToBottom.clearTopWall();
            
                currentCell.hasLeftWall = false;
                currentCell.hasRightWall = false;
                currentCell.hasTopWall = false;
                currentCell.hasBottomWall = false;
            
                cellToLeft.hasRightWall = false;
                cellToRight.hasLeftWall = false;
                cellToTop.hasBottomWall = false;
                cellToBottom.hasTopWall = false;
            }
            else Debug.Log("Cell with coords " + coordinates.x + " " + coordinates.y + " was skipped");
        }
    }
}
