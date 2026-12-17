using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class NavigationGridManager : MonoBehaviour
{
    [SerializeField] private Vector2 _areaSize = new Vector2(10f, 10f);
    [SerializeField, Min(0.01f)] private float _nodeSpacing = 1f;
    [SerializeField, Min(0.01f)] private float _collisionCheckRadius = 0.5f;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private NavigationGridNode _nodePrefab;
    [SerializeField, HideInInspector] private List<NavigationGridNode> _generatedNodes = new List<NavigationGridNode>();

    [System.NonSerialized] public NavigationGridNode[,] Nodes;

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
                NavigationGridNode node;
                if (_nodePrefab != null)
                {
                    GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(_nodePrefab.gameObject);
                    node = instance.GetComponent<NavigationGridNode>();
                }
                else
                {
                    GameObject instance = new GameObject("Grid Node");
                    node = instance.AddComponent<NavigationGridNode>();
                }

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
