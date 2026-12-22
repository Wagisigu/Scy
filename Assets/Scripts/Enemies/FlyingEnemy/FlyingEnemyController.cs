using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Health))]
public class FlyingEnemyController : MonoBehaviour
{
    #region Component References
    private Rigidbody2D _rb;
    private Animator _animator;
    private Health _health;
    private Navigator _navigator;
    [SerializeField] private FlyingEnemyData _flyingEnemyData;
    #endregion

    #region Serialized Settings
    [Header("Patrol Settings")]
    [SerializeField] private float _patrolSpeed = 1f;
    [SerializeField] private float _patrolRadius = 3f;

    [Header("Engage Settings")]
    [SerializeField] private float _chaseSpeed = 2f;
    [SerializeField] private float _detectionRadius = 5f;
    [SerializeField] private float _attackRange = 0.5f;
    #endregion

    #region State Machine
    public FlyingEnemyStateMachine StateMachine { get; private set; }
    public FlyingEnemyState IdleState { get; private set; }
    public FlyingEnemyState PatrolState { get; private set; }
    public FlyingEnemyState EngageState { get; private set; }
    public FlyingEnemyState AttackState { get; private set; }
    #endregion

    #region State Data
    public Vector2 PatrolOrigin { get; private set; }
    public int PatrolDirection { get; set; } = 1;
    public float PatrolSpeed => _patrolSpeed;
    public float PatrolRadius => _patrolRadius;
    public float ChaseSpeed => _chaseSpeed;
    public float DetectionRadius => _detectionRadius;
    public float AttackRange => _attackRange;
    public PlayerController PlayerTarget => PlayerController.Instance;
    #endregion

    #region Velocity Accessors
    public Vector2 CurrentVelocity => _rb.linearVelocity;
    public float CurrentVelocityY => _rb.linearVelocityY;
    public float CurrentVelocityX => _rb.linearVelocityX;
    #endregion

    private float _lastNavigationTime;

    #region Unity Lifecycle
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _health = GetComponent<Health>();
        _navigator = GetComponent<Navigator>();

        PatrolOrigin = transform.position;
        StateMachine = new FlyingEnemyStateMachine();
        IdleState = new FlyingEnemyIdleState(this, StateMachine, "Bat_Idle");
        PatrolState = new FlyingEnemyPatrolState(this, StateMachine, "Bat_Idle");
        EngageState = new FlyingEnemyEngageState(this, StateMachine, "Bat_Idle");
        AttackState = new FlyingEnemyAttackState(this, StateMachine, "Bat_Attack");
    }

    private void Start()
    {
        StateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        UpdateFacingDirection(CurrentVelocityX);
        StateMachine.Update();
    }

    private void FixedUpdate()
    {
        StateMachine.FixedUpdate();
    }

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.OnHealthChanged.AddListener(HandleHealthChanged);
            _health.OnDeath.AddListener(HandleDeath);
        }
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.OnHealthChanged.RemoveListener(HandleHealthChanged);
            _health.OnDeath.RemoveListener(HandleDeath);
        }
    }
    #endregion

    #region Movement
    public void SetVelocityX(float x)
    {
        _rb.linearVelocityX = x;
        UpdateFacingDirection(x);
    }

    public void SetVelocityY(float y)
    {
        _rb.linearVelocityY = y;
    }

    public void SetVelocity(Vector2 velocity)
    {
        _rb.linearVelocity = velocity;
        UpdateFacingDirection(velocity.x);
    }

    private void UpdateFacingDirection(float horizontalVelocity)
    {
        if (Mathf.Abs(horizontalVelocity) > 0.01f)
        {
            float direction = Mathf.Sign(horizontalVelocity);
            transform.localScale = new Vector3(direction * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    public void NavigateToPlayer()
    {
        // Check if the player is within range of just going to them directly
        if (PlayerTarget != null && Vector2.Distance(transform.position, PlayerTarget.transform.position) <= _flyingEnemyData.DirectChaseRange)
        {
            _rb.linearVelocity = (PlayerTarget.transform.position - transform.position).normalized * _flyingEnemyData.MoveSpeed;
        }
        else if (_navigator != null && PlayerTarget != null && Time.time - _lastNavigationTime > _flyingEnemyData.NavigationInterval)
        {
            _navigator.SetDestination(PlayerTarget.transform.position, _flyingEnemyData.MoveSpeed);
            _lastNavigationTime = Time.time;
        }
    }

    public void StopNavigation()
    {
        if (_navigator != null)
        {
            _navigator.StopFollowingPath();
        }
    }

    public void ManualFlip(int direction)
    {
        if (direction == 0) return;
        transform.localScale = new Vector3(Mathf.Sign(direction) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    public int FacingDirection => transform.localScale.x > 0 ? 1 : -1;
    #endregion

    #region Animation
    public void PlayAnimation(string animationName)
    {
        if (!string.IsNullOrEmpty(animationName))
        {
            _animator.Play(animationName);
        }
    }
    #endregion

    #region Detection
    public bool IsPlayerInRange()
    {
        PlayerController player = PlayerTarget;
        return player != null && Vector2.Distance(transform.position, player.transform.position) <= DetectionRadius;
    }
    #endregion

    #region Event Handlers
    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        Debug.Log($"Flying Enemy Health Updated: {currentHealth} / {maxHealth}");
    }

    private void HandleDeath()
    {
        Debug.Log("Flying enemy died!");
        Destroy(gameObject);
    }
    #endregion

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = Application.isPlaying ? PatrolOrigin : transform.position;
        Gizmos.DrawWireSphere(origin, 0.1f);
        Gizmos.DrawLine(origin + Vector3.left * _patrolRadius, origin + Vector3.right * _patrolRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }
}
