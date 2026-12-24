using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(Attack))]

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    #region Singleton
    public static PlayerController Instance;
    #endregion

    #region Component References
    private Rigidbody2D _rb;
    private Health _health;
    private Animator _animator;
    private PlayerInputHandler _inputHandler;
    private Attack _attack;
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private PlayerData _playerData;
    #endregion

    #region Contact Checks
    [Header("Ground Check Setup")]
    [SerializeField] private Transform[] _groundCheckPoints;
    private CircleCollider2D[] _groundCheckColliders;
    [SerializeField] private Transform _wallCheckPoint;
    private CircleCollider2D _wallCheckCollider;
    [SerializeField] private Transform _cliffCheckPoint;
    private CircleCollider2D _cliffCheckCollider;
    [SerializeField] private LayerMask _groundLayer;
    public bool IsGrounded { get; private set; }
    public bool IsWalled { get; private set; }
    public bool IsCliffed { get; private set; }
    public int WallDirection { get; private set; } // 1 for right wall, -1 for left wall
    #endregion

    #region State Machine
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerState WalkState { get; private set; }
    public PlayerState IdleState { get; private set; }
    public PlayerState JumpState { get; private set; }
    public PlayerState DoubleJumpState { get; private set; }
    public PlayerState AttackState { get; private set; }
    public PlayerState AirState { get; private set; }
    public PlayerState WallState { get; private set; }
    public PlayerState HangingState { get; private set; }
    public PlayerState ClimbingState { get; private set; }
    public PlayerState DodgeState { get; private set; }
    public PlayerState SprintState { get; private set; }
    #endregion

    #region Movement Control
    public bool IsOrientationLocked = false; // Flag to lock orientation changes
    public float CoyoteStartTime; // Time when the player left the ground
    public bool CanDoubleJump = true; // Flag to allow double jump
    private float _initialGravity;
    private bool _isMovementControlLocked = false; // Flag to lock velocity changes
    #endregion

    private Coroutine _movementLockCoroutine;
    private Coroutine _blinkCoroutine;
    private Color _spriteOgColor;
    private Vector2 _cliffHangPosition;
    private Vector2 _cliffTopPosition;
    private bool _isCliffTopPositionApplied;

    #region Velocity Accessors
    public Vector2 CurrentVelocity => _rb.linearVelocity;
    public float CurrentVelocityY => _rb.linearVelocityY;
    public float CurrentVelocityX => _rb.linearVelocityX;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _health = GetComponent<Health>();
        _inputHandler = GetComponent<PlayerInputHandler>();
        _attack = GetComponent<Attack>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteOgColor = _spriteRenderer.color;
        _groundCheckColliders = new CircleCollider2D[_groundCheckPoints.Length];

        for (int i = 0; i < _groundCheckPoints.Length; i++)
        {
            _groundCheckColliders[i] = _groundCheckPoints[i].GetComponent<CircleCollider2D>();
            if (_groundCheckColliders[i] == null)
            {
                Debug.LogError($"CircleCollider2D is not assigned to ground check point at index {i}.");
            }
        }
        _wallCheckCollider = _wallCheckPoint.GetComponent<CircleCollider2D>();
        if (_wallCheckCollider == null)
        {
            Debug.LogError("CircleCollider2D is not assigned to wall check point.");
        }
        _cliffCheckCollider = _cliffCheckPoint.GetComponent<CircleCollider2D>();
        if (_cliffCheckCollider == null)
        {
            Debug.LogError("CircleCollider2D is not assigned to cliff check point.");
        }

        _health.OnDamaged.AddListener(() => BlinkPlayer(0.5f, 0.5f)); // Blink for 0.5 seconds with a 0.1-second interval when damaged

        if (_playerData == null)
        {
            Debug.LogError("PlayerData is not assigned! Please assign PlayerData in the Inspector.");
            return;
        }

        StateMachine = new PlayerStateMachine();
        WalkState = new PlayerWalkState(this, _inputHandler, _playerData, StateMachine, "Walking");
        IdleState = new PlayerIdleState(this, _inputHandler, _playerData, StateMachine, "Idle");
        JumpState = new PlayerJumpState(this, _inputHandler, _playerData, StateMachine, "Jump");
        DoubleJumpState = new PlayerDoubleJumpState(this, _inputHandler, _playerData, StateMachine, "DoubleJump");
        AttackState = new PlayerAttackState(this, _inputHandler, _playerData, StateMachine, "Attacking");
        AirState = new PlayerAirState(this, _inputHandler, _playerData, StateMachine, "Airborne");
        WallState = new PlayerWallState(this, _inputHandler, _playerData, StateMachine, "WallClinging");
        HangingState = new PlayerHangingState(this, _inputHandler, _playerData, StateMachine, "Hanging");
        ClimbingState = new PlayerClimbingState(this, _inputHandler, _playerData, StateMachine, "Climbing");
        DodgeState = new PlayerDodgeState(this, _inputHandler, _playerData, StateMachine, "Roll");
        SprintState = new PlayerSprintState(this, _inputHandler, _playerData, StateMachine, "KatanaSprint");

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        StateMachine.Initialize(IdleState);
        _initialGravity = _rb.gravityScale;
    }

    // Update is called once per frame
    public void Update()
    {
        _animator.SetFloat("VerticalSpeed", _rb.linearVelocityY);
        _animator.SetFloat("HorizontalSpeed", _rb.linearVelocityX);
        IsGrounded = false;

        List<Collider2D> groundColliders = new();
        ContactFilter2D filter = new()
        {
            useLayerMask = true,
            layerMask = _groundLayer
        };

        for (int i = 0; i < _groundCheckPoints.Length; i++)
        {
            if (_groundCheckPoints[i] == null)
            {
                Debug.LogError($"Ground check point at index {i} is not assigned in the Inspector.");
            }
            else
            {
                if (Physics2D.OverlapCollider(_groundCheckColliders[i], filter, groundColliders) != 0)
                {
                    CanDoubleJump = true; // Reset double jump when grounded
                    IsGrounded = true;
                    break;
                }
            }
        }

        IsWalled = Physics2D.OverlapCollider(_wallCheckCollider, filter, groundColliders) != 0;
        if (IsWalled)
        {
            CanDoubleJump = true; // Reset double jump when walled
            WallDirection = _wallCheckPoint.position.x > transform.position.x ? 1 : -1;
            IsCliffed = Physics2D.OverlapCollider(_cliffCheckCollider, filter, groundColliders) == 0;
        }
        else
        {
            WallDirection = 0;
        }
        StateMachine.Update();
    }

    private void FixedUpdate()
    {
        StateMachine.FixedUpdate();
    }

    private void OnEnable()
    {
        // Subscribe to event listeners
        _health.OnHealthChanged.AddListener(HandleHealthChanged);
        _health.OnDeath.AddListener(HandleDeath);
    }

    private void OnDisable()
    {
        // Unsubscribe from event listeners
        _health.OnHealthChanged.RemoveListener(HandleHealthChanged);
        _health.OnDeath.RemoveListener(HandleDeath);
    }
    #endregion

    #region Movement & Velocity
    public void SetVelocityX(float x, float lockControl = 0)
    {
        if (_isMovementControlLocked) return;
        if (lockControl != 0) LockMovementControlForSecs(lockControl);
        _rb.linearVelocityX = x;
        Flip();
    }

    public void SetVelocityY(float y, float lockControl = 0)
    {
        if (_isMovementControlLocked) return;
        if (lockControl != 0) LockMovementControlForSecs(lockControl);
        _rb.linearVelocityY = y;
    }

    public void SetVelocity(Vector2 velocity, float lockControl = 0)
    {
        if (_isMovementControlLocked) return;
        if (lockControl != 0) LockMovementControlForSecs(lockControl);
        _rb.linearVelocity = velocity;
        Flip();
    }

    public void CutJump(float multiplier)
    {
        // Cuts upward velocity immediately if releasing early mid-ascent
        if (_rb.linearVelocityY > 0f)
        {
            _rb.linearVelocityY *= multiplier;
        }
    }

    public bool AttachToCliff()
    {
        float climbOffset = 0.4f * WallDirection;
        Vector2 rayOrigin = new(_rb.position.x + climbOffset, _cliffCheckPoint.position.y + _cliffCheckCollider.radius);
        float rayDistance = _rb.GetComponent<Collider2D>().bounds.size.y + _cliffCheckCollider.radius + _wallCheckCollider.radius;
        RaycastHit2D cliffHit = Physics2D.Raycast(rayOrigin, Vector2.down, rayDistance, _groundLayer);
        if (cliffHit.collider == null)
        {
            Debug.LogError($"Could not find the cliff top to attach the player. Ray origin: {rayOrigin}", this);
            return false;
        }

        _cliffHangPosition = new Vector2(_rb.position.x, cliffHit.point.y - 0.33f);
        _cliffTopPosition = new Vector2(_rb.position.x + climbOffset, cliffHit.point.y + 0.53f);
        _isCliffTopPositionApplied = false;

        _rb.linearVelocity = Vector2.zero;
        _rb.bodyType = RigidbodyType2D.Kinematic;
        _rb.position = _cliffHangPosition;
        Physics2D.SyncTransforms();
        return true;
    }

    public void SnapToCliffTop()
    {
        if (_isCliffTopPositionApplied) return;

        _rb.position = _cliffTopPosition;
        Physics2D.SyncTransforms();
        _isCliffTopPositionApplied = true;
    }

    public void DetachFromCliff()
    {
        SnapToCliffTop();
        _rb.linearVelocity = Vector2.zero;
        _rb.bodyType = RigidbodyType2D.Dynamic;
        Physics2D.SyncTransforms();
    }
    #endregion

    #region Gravity Control
    public void DisableGravity()
    {
        _rb.gravityScale = 0;
    }

    public void EnableGravity()
    {
        _rb.gravityScale = _initialGravity;
    }
    #endregion

    #region Animation
    public void PlayAnimation(string animationName)
    {
        _animator.Play(animationName);
    }

    public void BlinkPlayer(float duration, float blinkInterval)
    {
        _blinkCoroutine = StartCoroutine(BlinkCoroutine(duration, blinkInterval));
    }
    #endregion

    #region Movement Control
    public void LockMovementControlForSecs(float seconds)
    {
        _isMovementControlLocked = true;
        if (seconds == -1f)
        {
            return; // Lock indefinitely
        }
        _movementLockCoroutine = StartCoroutine(LockMovementControlCoroutine(seconds));
    }

    public void UnlockMovementControl()
    {
        _isMovementControlLocked = false;
        if (_movementLockCoroutine != null)
        {
            StopCoroutine(_movementLockCoroutine);
            _movementLockCoroutine = null;
        }
    }

    private IEnumerator LockMovementControlCoroutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        _isMovementControlLocked = false;
    }
    #endregion

    #region Facing Direction
    private void Flip()
    {
        if (IsOrientationLocked) return;

        if (_inputHandler.MoveInput.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (_inputHandler.MoveInput.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    public void ManualFlip(int direction)
    {
        if (direction > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (direction < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    public int FacingDirection => transform.localScale.x > 0 ? 1 : -1;
    #endregion

    #region Event Handlers
    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        Debug.Log($"Player Health Updated: {currentHealth} / {maxHealth}");
    }

    private void HandleDeath()
    {
        Debug.Log("Player died!");
        Destroy(gameObject);
    }
    #endregion

    public void SetInvulnerability(bool isInvulnerable)
    {
        _health.ManualInvulnerability = isInvulnerable;
    }

    private IEnumerator BlinkCoroutine(float duration, float blinkInterval)
    {
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            _spriteRenderer.color = new Color(255f, 255f, 255f, 0.5f); // Make the player invisible
            yield return new WaitForSeconds(blinkInterval / 2f);
            _spriteRenderer.color = _spriteOgColor; // Restore the original color
            yield return new WaitForSeconds(blinkInterval / 2f);
            elapsedTime += blinkInterval;
        }

        _blinkCoroutine = null; // Reset the coroutine reference when done
    }

    // Show gizmos for ground and wall check points in the editor
    private void OnDrawGizmosSelected()
    {
    }
}
