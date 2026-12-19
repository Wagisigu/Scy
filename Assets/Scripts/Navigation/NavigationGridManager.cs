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
    [SerializeField, Min(0f)] private float _gizmoRadius = 0.1f;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField, HideInInspector] private bool[] _serializedAccessibility = System.Array.Empty<bool>();

    [System.NonSerialized] public bool[,] IsAccessible;

    public List<Vector2> GetPath(Vector2 start, Vector2 end)
    {
        if (IsAccessible == null || IsAccessible.Length == 0)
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
        List<Vector2Int> pathNodes = AStarPathFinder.FindPath(IsAccessible, startIndex, endIndex);
        if (pathNodes == null)
        {
            Debug.LogWarning("No path found between the specified positions.", this);
            return null;
        }
        List<Vector2> pathPositions = new();
        foreach (Vector2Int index in pathNodes)
        {
            pathPositions.Add(GetNodePosition(index));
        }
        return pathPositions;
    }

    private bool TryGetClosestIndex(Vector2 position, out Vector2Int index)
    {
        index = default;
        if (IsAccessible == null || IsAccessible.Length == 0)
        {
            return false;
        }

        Vector2 offset = position - (Vector2)transform.position;
        int columnIndex = Mathf.RoundToInt(Vector2.Dot(offset, transform.right) / _nodeSpacing);
        int rowIndex = Mathf.RoundToInt(Vector2.Dot(offset, transform.up) / _nodeSpacing);

        if (columnIndex < 0 || columnIndex >= IsAccessible.GetLength(0)
            || rowIndex < 0 || rowIndex >= IsAccessible.GetLength(1))
        {
            return false;
        }

        index = new Vector2Int(columnIndex, rowIndex);
        return true;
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

        if (IsAccessible == null)
        {
            RebuildGridArray();
        }
        if (IsAccessible == null)
        {
            return;
        }

        for (int y = 0; y < IsAccessible.GetLength(1); y++)
        {
            for (int x = 0; x < IsAccessible.GetLength(0); x++)
            {
                Gizmos.color = IsAccessible[x, y] ? Color.yellow : Color.red;
                Gizmos.DrawSphere(GetNodePosition(new Vector2Int(x, y)), _gizmoRadius);
            }
        }
    }

    private void Awake()
    {
        RebuildGridArray();
    }

    private void OnValidate()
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

        int columns = GetNodeCount(_areaSize.x);
        int rows = GetNodeCount(_areaSize.y);
        IsAccessible = new bool[columns, rows];
        _serializedAccessibility = new bool[columns * rows];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                Vector2 nodePosition = GetNodePosition(new Vector2Int(x, y));
                bool overlapsGround = Physics2D.OverlapPoint(nodePosition, _groundLayer) != null
                    || Physics2D.OverlapCircle(nodePosition, _collisionCheckRadius, _groundLayer) != null;
                IsAccessible[x, y] = !overlapsGround;
                _serializedAccessibility[y * columns + x] = IsAccessible[x, y];
            }
        }

        EditorUtility.SetDirty(this);
    }
#endif

    private void RebuildGridArray()
    {
        if (!HasValidSettings() || _serializedAccessibility == null)
        {
            IsAccessible = null;
            return;
        }

        int columns = GetNodeCount(_areaSize.x);
        int rows = GetNodeCount(_areaSize.y);
        if (_serializedAccessibility.Length != columns * rows)
        {
            IsAccessible = null;
            return;
        }

        IsAccessible = new bool[columns, rows];
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                IsAccessible[x, y] = _serializedAccessibility[y * columns + x];
            }
        }
    }

    private Vector2 GetNodePosition(Vector2Int index)
    {
        return (Vector2)transform.position
            + (Vector2)transform.right * (index.x * _nodeSpacing)
            + (Vector2)transform.up * (index.y * _nodeSpacing);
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
