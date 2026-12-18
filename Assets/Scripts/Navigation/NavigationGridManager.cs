using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class NavigationGridManager : MonoBehaviour
{
    [SerializeField] private Vector2 _areaSize = new(10f, 10f);
    [SerializeField, Min(0.01f)] private float _nodeSpacing = 1f;
    [SerializeField, Min(0.01f)] private float _collisionCheckRadius = 0.5f;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField, HideInInspector] private List<NavigationGridNode> _generatedNodes = new();

    [System.NonSerialized] public NavigationGridNode[,] Nodes;

    public List<Vector2> GetPath(Vector2 start, Vector2 end)
    {
        if (Nodes == null || Nodes.Length == 0)
        {
            Debug.LogWarning("Navigation grid is not generated or empty.", this);
            return null;
        }
        if (!TryGetClosestIndex(start, out Vector2Int startIndex)
            || !TryGetClosestIndex(end, out Vector2Int endIndex))
        {
            Debug.LogWarning("Start or end position is outside the navigation grid.", this);
            return null;
        }
        List<Vector2Int> pathNodes = FindPath(startIndex, endIndex, Nodes);
        if (pathNodes == null)
        {
            Debug.LogWarning("No path found between the specified positions.", this);
            return null;
        }
        List<Vector2> pathPositions = new();
        foreach (Vector2Int index in pathNodes)
        {
            pathPositions.Add(Nodes[index.x, index.y].transform.position);
        }
        return pathPositions;
    }

    private bool TryGetClosestIndex(Vector2 position, out Vector2Int index)
    {
        index = default;
        if (Nodes == null || Nodes.Length == 0)
        {
            return false;
        }

        Vector2 offset = position - (Vector2)transform.position;
        int columnIndex = Mathf.RoundToInt(Vector2.Dot(offset, transform.right) / _nodeSpacing);
        int rowIndex = Mathf.RoundToInt(Vector2.Dot(offset, transform.up) / _nodeSpacing);

        if (columnIndex < 0 || columnIndex >= Nodes.GetLength(0)
            || rowIndex < 0 || rowIndex >= Nodes.GetLength(1))
        {
            return false;
        }

        index = new Vector2Int(columnIndex, rowIndex);
        return true;
    }

    private List<Vector2Int> FindPath(Vector2Int startIndex, Vector2Int endIndex, NavigationGridNode[,] grid)
    {
        // Implement your pathfinding algorithm here (e.g., A* or Dijkstra's algorithm)
        // This is a placeholder implementation that returns a direct path if both nodes are accessible
        if (!grid[startIndex.x, startIndex.y].IsAccessible || !grid[endIndex.x, endIndex.y].IsAccessible)
        {
            return null;
        }

        // Create a grid of AStarNodes corresponding to the NavigationGridNodes
        Vector2Int[,] parentGrid = new Vector2Int[grid.GetLength(0), grid.GetLength(1)];
        int[,] gCostGrid = new int[grid.GetLength(0), grid.GetLength(1)];
        int[,] hCostGrid = new int[grid.GetLength(0), grid.GetLength(1)];
        for (int x = 0; x < grid.GetLength(0); x++)
        {
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                hCostGrid[x, y] = GetHCost(new Vector2Int(x, y), endIndex);
            }
        }

        List<Vector2Int> openSet = new();
        List<Vector2Int> closedSet = new();

        openSet.Add(startIndex);

        while(openSet.Count > 0)
        {
            Vector2Int currentIndex = openSet[0];
            int currentNodeIndex = 0;
            int currentFCost = gCostGrid[currentIndex.x, currentIndex.y] + hCostGrid[currentIndex.x, currentIndex.y];
            for (int i = 1; i < openSet.Count; i++)
            {
                int fCost = gCostGrid[openSet[i].x, openSet[i].y] + hCostGrid[openSet[i].x, openSet[i].y];
                if (fCost < currentFCost)
                {
                    currentIndex = openSet[i];
                    currentNodeIndex = i;
                }
            }
            openSet.RemoveAt(currentNodeIndex);
            closedSet.Add(currentIndex);
            if (currentIndex == endIndex)
            {
                return RetracePath(startIndex, endIndex, parentGrid);
            }
            foreach (Vector2Int neighbor in GetNeighbors(currentIndex, grid))
            {
                if (!Nodes[neighbor.x, neighbor.y].IsAccessible || closedSet.Contains(neighbor))
                {
                    continue;
                }
                // Update gCost for the neighbor
                int tentativeGCost = gCostGrid[currentIndex.x, currentIndex.y] + 1; // Assuming uniform cost for moving to a neighbor
                if (tentativeGCost < gCostGrid[neighbor.x, neighbor.y] || !openSet.Contains(neighbor))
                {
                    gCostGrid[neighbor.x, neighbor.y] = tentativeGCost;
                    parentGrid[neighbor.x, neighbor.y] = currentIndex;
                }
                if (!openSet.Contains(neighbor))
                {
                    openSet.Add(neighbor);
                }
            }
        }
        return null;
    }

    private List<Vector2Int> RetracePath(Vector2Int startIndex, Vector2Int endIndex, Vector2Int[,] parentGrid)
    {
        List<Vector2Int> path = new();
        Vector2Int currentIndex = endIndex;
        while (currentIndex != startIndex)
        {
            path.Add(currentIndex);
            currentIndex = parentGrid[currentIndex.x, currentIndex.y];
        }
        path.Reverse();
        return path;
    }

    private List<Vector2Int> GetNeighbors(Vector2Int index, NavigationGridNode[,] grid)
    {
        List<Vector2Int> neighbors = new();
        int columns = grid.GetLength(0);
        int rows = grid.GetLength(1);
        // Check the four cardinal directions (up, down, left, right)
        Vector2Int[] directions = new Vector2Int[]
        {
            new Vector2Int(0, 1),   // Up
            new Vector2Int(0, -1),  // Down
            new Vector2Int(-1, 0),  // Left
            new Vector2Int(1, 0)    // Right
        };
        foreach (Vector2Int direction in directions)
        {
            Vector2Int neighborIndex = index + direction;
            if (neighborIndex.x >= 0 && neighborIndex.x < columns && neighborIndex.y >= 0 && neighborIndex.y < rows)
            {
                neighbors.Add(neighborIndex);
            }
        }
        return neighbors;
    }

    private int GetHCost(Vector2Int startIndex, Vector2Int endIndex)
    {
        return Mathf.Abs(startIndex.x - endIndex.x) + Mathf.Abs(startIndex.y - endIndex.y);
    }

    private void OnDrawGizmos()
    {
        if (!IsFinite(_areaSize.x) || !IsFinite(_areaSize.y) || _areaSize.x < 0f || _areaSize.y < 0f)
        {
            return;
        }

        Vector3 origin = transform.position;
        Vector3 right = origin + transform.right * _areaSize.x;
        Vector3 top = origin + transform.up * _areaSize.y;
        Vector3 topRight = right + transform.up * _areaSize.y;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origin, right);
        Gizmos.DrawLine(right, topRight);
        Gizmos.DrawLine(topRight, top);
        Gizmos.DrawLine(top, origin);
    }

    private void Awake()
    {
        RebuildGridArray();
    }

#if UNITY_EDITOR
    public void GenerateGrid()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Generate the navigation grid in Edit mode.", this);
            return;
        }

        if (!HasValidSettings())
        {
            Debug.LogError("Grid area dimensions must be finite and non-negative, and node spacing must be finite and greater than zero.", this);
            return;
        }

        if (_groundLayer.value == 0)
        {
            Debug.LogError("Assign the Ground layer before generating the navigation grid.", this);
            return;
        }

        Physics2D.SyncTransforms();
        Undo.RecordObject(this, "Generate Navigation Grid");
        if (_generatedNodes == null)
        {
            _generatedNodes = new List<NavigationGridNode>();
        }

        foreach (NavigationGridNode node in _generatedNodes)
        {
            if (node != null)
            {
                Undo.DestroyObjectImmediate(node.gameObject);
            }
        }

        _generatedNodes.Clear();

        int columns = GetNodeCount(_areaSize.x);
        int rows = GetNodeCount(_areaSize.y);
        Nodes = new NavigationGridNode[columns, rows];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                GameObject instance = new("Grid Node");
                NavigationGridNode node = instance.AddComponent<NavigationGridNode>();

                Undo.RegisterCreatedObjectUndo(node.gameObject, "Generate Navigation Grid");
                Undo.SetTransformParent(node.transform, transform, "Parent Navigation Grid Node");
                node.name = "Grid Node (" + x + ", " + y + ")";
                node.transform.position = transform.position
                    + transform.right * (x * _nodeSpacing)
                    + transform.up * (y * _nodeSpacing);

                Vector2 nodePosition = node.transform.position;
                bool overlapsGround = Physics2D.OverlapPoint(nodePosition, _groundLayer) != null
                    || Physics2D.OverlapCircle(nodePosition, _collisionCheckRadius, _groundLayer) != null;
                node.SetAccessible(!overlapsGround);

                Nodes[x, y] = node;
                _generatedNodes.Add(node);
            }
        }

        EditorUtility.SetDirty(this);
    }
#endif

    private void RebuildGridArray()
    {
        if (!HasValidSettings() || _generatedNodes == null)
        {
            Nodes = null;
            return;
        }

        int columns = GetNodeCount(_areaSize.x);
        int rows = GetNodeCount(_areaSize.y);
        if (_generatedNodes.Count != columns * rows)
        {
            Nodes = null;
            return;
        }

        Nodes = new NavigationGridNode[columns, rows];
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                Nodes[x, y] = _generatedNodes[y * columns + x];
            }
        }
    }

    private bool HasValidSettings()
    {
        return IsFinite(_areaSize.x)
            && IsFinite(_areaSize.y)
            && _areaSize.x >= 0f
            && _areaSize.y >= 0f
            && IsFinite(_nodeSpacing)
            && _nodeSpacing > 0f;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    private int GetNodeCount(float length)
    {
        return Mathf.FloorToInt(length / _nodeSpacing) + 1;
    }
}
