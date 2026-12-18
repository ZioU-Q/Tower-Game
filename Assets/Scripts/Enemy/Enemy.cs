using System;
using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    private bool _isBurning = false;
    private float _burnDamagePerSecond;
    private Coroutine _burnCoroutine;

    [Header("移动设置")]
    [SerializeField] private EnemyData data;
    public EnemyData Data => data;

    [Header("类型设置")]
    [Tooltip("勾选后关闭炮塔转向逻辑，并启用左右镜像翻转（Boss 用）")]
    [SerializeField] private bool isBoss = false;
    public bool IsBoss => isBoss;

    public static event Action<EnemyData> OnEnemyReachedEnd;
    public static event Action<Enemy> OnEnemyDestroyed;

    private Path _currentPath;

    [Header("炮塔转向设置")]
    [SerializeField] private Transform turret;
    [SerializeField] private float turretRotateSpeed = 5f;
    [SerializeField] private float turretInitialAngleOffset = 0f;

    private Vector3 _targetPosition;
    private int _currentWaypoint;
    private float _lives;
    private float _maxlives;

    [SerializeField] private Transform healthBar;
    private Vector3 _healthBarOriginalScale;
    private bool _hasBeenCounted = false;

    private bool _isFirstTurn = true;

    private Quaternion _turretInitialLocalRotation;

   
    private Vector3 _originalLocalScale;  //镜像反转
    private bool _facingRight = true;      

    private void Awake()
    {
        _currentPath = GameObject.Find("Path").GetComponent<Path>();
        _healthBarOriginalScale = healthBar.localScale;

       
        _originalLocalScale = transform.localScale;
        _facingRight = true;

        if (!isBoss && turret != null)
        {
            _turretInitialLocalRotation = turret.localRotation;
        }
    }

    private void OnEnable()
    {
        _currentWaypoint = 0;
        _targetPosition = _currentPath.GetPosition(_currentWaypoint);

        _isFirstTurn = true;

        
        if (isBoss)
        {
            _facingRight = true;
            transform.localScale = _originalLocalScale;
        }
    }

    void Update()
    {
        if (_hasBeenCounted) return;

        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, data.speed * Time.deltaTime);

       
        if (isBoss)
        {
            UpdateBossFacing();
        }
        else if (turret != null)
        {
            Vector3 direction = _targetPosition - transform.position;

            if (direction.magnitude > 0.01f)
            {
                if (!_isFirstTurn)
                {
                    float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    float finalAngle = targetAngle + turretInitialAngleOffset;

                    Quaternion targetRotation = Quaternion.Euler(0f, 0f, finalAngle);

                    turret.rotation = Quaternion.Slerp(turret.rotation, targetRotation, turretRotateSpeed * Time.deltaTime);
                }

                if (_isFirstTurn && (transform.position - _currentPath.GetPosition(0)).magnitude > 0.1f)
                {
                    _isFirstTurn = false;
                }
            }
        }

        float relativeDistance = (transform.position - _targetPosition).magnitude;
        if (relativeDistance < 0.1f)
        {
            if (_currentWaypoint < _currentPath.Waypoints.Length - 1)
            {
                _currentWaypoint++;
                _targetPosition = _currentPath.GetPosition(_currentWaypoint);
            }
            else
            {
                _hasBeenCounted = true;
                OnEnemyReachedEnd?.Invoke(data);
                ResetState();
                gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 【新增】根据水平移动方向翻转 Boss 朝向
    /// 初始朝右（localScale.x 为正），向左移动时镜像
    /// </summary>
    private void UpdateBossFacing()
    {
        float deltaX = _targetPosition.x - transform.position.x;

        
        if (Mathf.Abs(deltaX) < 0.01f) return;

        bool shouldFaceRight = deltaX > 0;

        
        if (shouldFaceRight != _facingRight)
        {
            _facingRight = shouldFaceRight;

            Vector3 scale = _originalLocalScale;
            
            scale.x = _facingRight
                ? Mathf.Abs(_originalLocalScale.x)
                : -Mathf.Abs(_originalLocalScale.x);
            transform.localScale = scale;
        }
    }

    private void ResetState()
    {
        _currentWaypoint = 0;
        _targetPosition = _currentPath.GetPosition(0);
        _isFirstTurn = true;

        _lives = 0f;
        _maxlives = 0f;

        if (healthBar != null)
        {
            healthBar.localScale = _healthBarOriginalScale;
        }

        transform.rotation = Quaternion.identity;

        
        if (isBoss)
        {
            _facingRight = true;
            transform.localScale = _originalLocalScale;
        }

        if (!isBoss && turret != null)
        {
            turret.localRotation = _turretInitialLocalRotation;
            turret.Rotate(0f, 0f, 0f);
        }

        if (healthBar != null)
        {
            healthBar.Rotate(0f, 0f, 0f);
        }
    }

    public void TakeDamage(float damage)
    {
        if (_hasBeenCounted) return;
        _lives -= damage;
        _lives = Math.Max(_lives, 0);
        UpdateHealthBar();

        if (_lives <= 0)
        {
            _hasBeenCounted = true;
            OnEnemyDestroyed?.Invoke(this);
            ResetState();
            gameObject.SetActive(false);
        }
    }

    private void UpdateHealthBar()
    {
        if (_maxlives <= 0f) return;

        float healthPercent = _lives / _maxlives;
        Vector3 scale = _healthBarOriginalScale;
        scale.x = _healthBarOriginalScale.x * healthPercent;
        healthBar.localScale = scale;
    }

    public void Initialize(float healthMultiplier)
    {
        _hasBeenCounted = false;
        _maxlives = data.lives * healthMultiplier;
        _lives = _maxlives;
        UpdateHealthBar();
    }

    /// <summary>
    /// 施加灼烧效果
    /// </summary>
    public void ApplyBurn(float duration, float damagePerSecond)
    {
        if (_isBurning)
        {
            StopCoroutine(_burnCoroutine);
        }

        _burnDamagePerSecond = damagePerSecond;
        _burnCoroutine = StartCoroutine(BurnCoroutine(duration));
    }

    private IEnumerator BurnCoroutine(float duration)
    {
        _isBurning = true;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float totalDamage = _burnDamagePerSecond * elapsed;

            TakeDamage(_burnDamagePerSecond * Time.deltaTime);

            yield return null;
        }

        _isBurning = false;
    }
}