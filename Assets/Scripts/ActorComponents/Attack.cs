using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    [SerializeField] private int _attackStrength = 0;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private CapsuleCollider2D _collider; // Reference to the capsule collider for the attack hitbox


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void EnableAttackHitbox()
    {
        // Detect collisions with enemies here using a capsule collider
        Physics.SyncTransforms();
        List<Collider2D> enemyColliders = new();
        ContactFilter2D filter = new()
        {
            useLayerMask = true,
            layerMask = _enemyLayer
        };
        Physics2D.OverlapCollider(
            _collider,
            filter,
            enemyColliders);

        foreach (Collider2D enemyCollider in enemyColliders)
        {
            // Print out the name of the enemy hit for debugging purposes
            Debug.Log($"Hit enemy: {enemyCollider.name}");
            // get enemy health component and apply damage
            Health enemyHealth = enemyCollider.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(_attackStrength);
            }
        }
    }
}
