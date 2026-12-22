using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "FlyingEnemyData", menuName = "Scriptable Objects/FlyingEnemyData")]
public class FlyingEnemyData : ScriptableObject
{
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private float _health = 100f;
    [SerializeField] private float _navigationInterval = 1f;
    [SerializeField] private float _directChaseRange = 2f;

    public float MoveSpeed => _moveSpeed;
    public float Health => _health;
    public float NavigationInterval => _navigationInterval;
    public float DirectChaseRange => _directChaseRange;
}
