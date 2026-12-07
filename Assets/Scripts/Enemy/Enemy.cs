using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private EnemyData data;
    public EnemyData Data => data;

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


    private bool _isFirstTurn = true;

    // ★ 新增：缓存炮塔的初始本地旋转，用于回收时还原
    private Quaternion _turretInitialLocalRotation;

    private void Awake()
    {
        _currentPath = GameObject.Find("Path").GetComponent<Path>();
        _healthBarOriginalScale = healthBar.localScale;

        // ★ 新增：记录炮塔在预制体上的原始朝向（只记录一次）
        if (turret != null)
        {
            _turretInitialLocalRotation = turret.localRotation;
        }
    }

    private void OnEnable()
    {
        _currentWaypoint = 0;
        _targetPosition = _currentPath.GetPosition(_currentWaypoint);

        _isFirstTurn = true;
    }

    void Update()
    {
        // 1. 移动逻辑
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, data.speed * Time.deltaTime);

        // 2. 炮塔转向逻辑
        if (turret != null)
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

        // 3. 距离判定与切换路点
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
                // ★ 核心修改：到达终点，先通知并重置状态，再回收
                OnEnemyReachedEnd?.Invoke(data);
                ResetState();
                gameObject.SetActive(false);
            }
        }
    }

    // ★ 改进：回收前统一还原运行时状态
    private void ResetState()
    {
        _currentWaypoint = 0;
        _targetPosition = _currentPath.GetPosition(0);
        _isFirstTurn = true;

        _lives = 0f;
        _maxlives = 0f;

        // 先将血条还原为满血外观，再隐藏敌人
        if (healthBar != null)
        {
            healthBar.localScale = _healthBarOriginalScale;
        }

        // 先还原车体朝向，再还原炮塔相对车体的初始朝向
        transform.rotation = Quaternion.identity;

        if (turret != null)
        {
            turret.localRotation = _turretInitialLocalRotation;
        }

        // 确保炮塔的子物体同步更新世界变换
        if (turret != null)
        {
            turret.Rotate(0f, 0f, 0f);
        }

        if (healthBar != null)
        {
            healthBar.Rotate(0f, 0f, 0f);
        }
    }

    public void TakeDamage(float damage)
    {
        _lives -= damage;
        _lives = Math.Max(_lives, 0);
        UpdateHealthBar();

        if (_lives <= 0)
        {
            OnEnemyDestroyed?.Invoke(this);
            ResetState();
            gameObject.SetActive(false);
        }
    }

    private void UpdateHealthBar()
    {
        float healthPercent = _lives / _maxlives;
        Vector3 scale = _healthBarOriginalScale;
        scale.x = _healthBarOriginalScale.x * healthPercent;
        healthBar.localScale = scale;
    }

    public void Initialize(float healthMultiplier)
    {
        _maxlives = data.lives * healthMultiplier;
        _lives = _maxlives;
        UpdateHealthBar();
    }
}