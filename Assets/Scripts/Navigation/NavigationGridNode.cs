using UnityEngine;

public class NavigationGridNode : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _gizmoRadius = 0.1f;
    [SerializeField] private bool _isAccessible = true;

    public bool IsAccessible => _isAccessible;

    public void SetAccessible(bool accessible)
    {
        _isAccessible = accessible;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = _isAccessible ? Color.yellow : Color.red;
        Gizmos.DrawSphere(transform.position, _gizmoRadius);
    }
}
