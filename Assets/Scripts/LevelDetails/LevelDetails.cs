using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class LevelDetails
{
    private float _time;
    private string _groupName;
    private RecursiveCamera.CameraRenderMode _cameraMode;
    private List<CubeDetails> _cubeDetailsList = new();

    public float Time
    {
        get => _time;
        set => _time = value;
    }

    public string GroupName
    {
        get => _groupName;
        set => _groupName = value;
    }

    public RecursiveCamera.CameraRenderMode CamerMode
    {
        get => _cameraMode;
        set => _cameraMode = value;
    }

    public List<CubeDetails> CubeDetailsList
    {
        get => _cubeDetailsList;
        set => _cubeDetailsList = value;
    }

    public void LogProperties()
    {
        Debug.Log($"[LevelDetails] Time: {Time}");

        if (CubeDetailsList == null)
        {
            Debug.Log("[LevelDetails] CubeDetailsList: null");
            return;
        }

        Debug.Log($"[LevelDetails] CubeDetailsList count: {CubeDetailsList.Count}");

        for (int i = 0; i < CubeDetailsList.Count; i++)
        {
            Debug.Log($"[LevelDetails] CubeDetails[{i}]:");

            if (CubeDetailsList[i] == null)
            {
                Debug.Log("null");
                continue;
            }

            CubeDetailsList[i].LogProperties();
        }
    }
}

public class CubeDetails
{
    private string _cubeID; // Used to init
    private CubeType _cubeType; // Used to init
    private string _colorID;
    private bool _isPlayer;
    private bool _isFlipped;
    private bool _isPossessable;
    private bool _isSecondaryPlayer;
    private string _mainCubeID;
    private List<List<List<string>>> _childCubeIdsGrid;

    public string CubeID
    {
        get => _cubeID;
        set => _cubeID = value;
    }
    public CubeType CubeType
    {
        get => _cubeType;
        set => _cubeType = value;
    }
    public string ColorID
    {
        get => _colorID;
        set => _colorID = value;
    }
    public bool IsPlayer
    {
        get => _isPlayer;
        set => _isPlayer = value;
    }
    public bool IsFlipped
    {
        get => _isFlipped;
        set => _isFlipped = value;
    }
    public bool IsPossessable
    {
        get => _isPossessable;
        set => _isPossessable = value;
    }
    public bool IsSecondaryPlayer
    {
        get => _isSecondaryPlayer;
        set => _isSecondaryPlayer = value;
    }
    public string MainCubeID
    {
        get => _mainCubeID;
        set => _mainCubeID = value;
    }
    public List<List<List<string>>> ChildCubeIdsGrid
    {
        get
        {
            return _childCubeIdsGrid;
            // if (_childCubeIdsGrid == null) return null;

            // string[,] result;
            // int rowCount = _childCubeIdsGrid.Count;
            // int colCount = 0;

            // for (int row = 0; row < _childCubeIdsGrid.Count; row++)
            // {
            //     if (colCount < _childCubeIdsGrid[rowCount].Count)
            //     {
            //         colCount = _childCubeIdsGrid[rowCount].Count;
            //     }
            // }
            // result = new string[rowCount, colCount];

            // for (int row = 0; row < _childCubeIdsGrid.Count; row++)
            // {
            //     for (int col = 0; col < _childCubeIdsGrid[row].Count; col++)
            //     {
            //         result[row, col] = _childCubeIdsGrid[row][col];
            //     }
            // }
            // return result;
        }
        set => _childCubeIdsGrid = value;
    }

    public Vector2Int GridSize
    {
        get
        {
            if (_childCubeIdsGrid == null)
            {
                return new(0, 0);
            }

            int rowCount = _childCubeIdsGrid.Count;
            int colCount = 0;

            for (int row = 0; row < _childCubeIdsGrid.Count; row++)
            {
                if (_childCubeIdsGrid[rowCount] == null)
                {
                    continue;
                }
                if (colCount < _childCubeIdsGrid[rowCount].Count)
                {
                    colCount = _childCubeIdsGrid[rowCount].Count;
                }
            }
            return new(rowCount, colCount);
        }
    }

    public void LogProperties()
    {
        StringBuilder log = new StringBuilder()
            .AppendLine("[CubeDetails]")
            .AppendLine($"CubeID: {CubeID}")
            .AppendLine($"CubeType: {CubeType}")
            .AppendLine($"ColorID: {ColorID}")
            .AppendLine($"IsPlayer: {IsPlayer}")
            .AppendLine($"IsFlipped: {IsFlipped}")
            .AppendLine($"IsPossessable: {IsPossessable}")
            .AppendLine($"IsSecondaryPlayer: {IsSecondaryPlayer}")
            .AppendLine($"MainCubeID: {MainCubeID}");

        if (ChildCubeIdsGrid == null)
        {
            log.Append("CubeGrid: null");
        }
        else
        {
            log.AppendLine("CubeGrid:");

            for (int rowIndex = 0; rowIndex < _childCubeIdsGrid.Count; rowIndex++)
            {
                List<List<string>> row = _childCubeIdsGrid[rowIndex];
                log.Append($"  [{rowIndex}]: ");

                if (row == null)
                {
                    log.Append("null");
                }
                else
                {
                    log.Append('[');
                    List<string> logRow = new();
                    foreach (var slot in row)
                    {
                        logRow.Add(string.Join(",", slot));
                    }
                    log.AppendJoin("|", logRow);
                    log.Append(']');
                }

                if (rowIndex < _childCubeIdsGrid.Count - 1)
                {
                    log.AppendLine();
                }
            }
        }

        Debug.Log(log.ToString());
    }
}
