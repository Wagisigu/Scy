using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Navigator : MonoBehaviour
{
    [SerializeField] private NavigationGridManager _gridManager;
    [SerializeField, Min(0.01f)] private float _moveSpeed = 2f;
    [SerializeField, Min(0.001f)] private float _waypointTolerance = 0.05f;

    private Rigidbody2D _rb;
    private List<Vector2> _path;
    private int _currentWaypointIndex;

    public bool IsFollowingPath => _path != null && _currentWaypointIndex < _path.Count;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public bool SetDestination(Vector2 destination, float moveSpeed)
    {
        _moveSpeed = moveSpeed;
        if (_gridManager == null)
        {
            Debug.LogError("A NavigationGridManager must be assigned to the Navigator.", this);
            StopFollowingPath();
            return false;
        }

        List<Vector2> path = _gridManager.GetPath(_rb.position, destination);
        if (path == null)
        {
            StopFollowingPath();
            return false;
        }

        _path = path;
        _currentWaypointIndex = 0;
        return true;
    }

    public void StopFollowingPath()
    {
        _path = null;
        _currentWaypointIndex = 0;
        _rb.linearVelocity = Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (!IsFollowingPath)
        {
            return;
        }

        Vector2 target = _path[_currentWaypointIndex];
        Vector2 position = _rb.position;
        if (Vector2.Distance(position, target) <= _waypointTolerance)
        {
            _rb.MovePosition(target);
            _currentWaypointIndex++;
            if (!IsFollowingPath)
            {
                _path = null;
                _rb.linearVelocity = Vector2.zero;
            }
            return;
        }
        _rb.linearVelocity = (target - position).normalized * _moveSpeed;
    }
}
