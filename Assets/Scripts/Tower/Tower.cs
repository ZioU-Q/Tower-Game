using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData data;
    [SerializeField] private Transform turret;
    [SerializeField] private Transform firePoint;

    [SerializeField] private float turretOffsetAngle = -90f;

    private CircleCollider2D _circleCollider;
    private List<Enemy> _enemiesInRange;
    private ObjectPooler _projectilePool;

    private float _shootTimer;

    [SerializeField] private bool isUpgraded = false;

    private float _currentDamage;
    private float _currentShootInterval;
    private float _currentRange;

    public bool IsUpgraded => isUpgraded;

    private void OnEnable()
    {
        Enemy.OnEnemyDestroyed += HandleEnemyDestroyed;
    }

    private void OnDisable()
    {
        Enemy.OnEnemyDestroyed -= HandleEnemyDestroyed;
    }

    private void Start()
    {
        if (turret == null)
        {
            turret = transform;
        }

        if (firePoint == null)
        {
            firePoint = transform;
        }

        _circleCollider = GetComponent<CircleCollider2D>();

        _enemiesInRange = new List<Enemy>();
        _projectilePool = GetComponent<ObjectPooler>();

        // 【修改】只有场景里手动摆放、Inspector 已配好 data 的炮塔才在这里初始化
        // 运行时 Instantiate 的炮塔由 Platform 调用 Initialize() 来初始化
        if (data != null)
        {
            InitRuntimeStats();
            _shootTimer = _currentShootInterval;
        }
        else
        {
            // 等 Initialize 被调用后再设置
            _shootTimer = 0f;
        }
    }

    /// <summary>用 TowerData 初始化运行时数值</summary>
    private void InitRuntimeStats()
    {
        // 【新增】null 保护，防止 data 未注入时崩溃
        if (data == null)
        {
            Debug.LogError("Tower.InitRuntimeStats：data 为空，跳过初始化喵！");
            return;
        }

        _currentDamage = data.damage;
        _currentShootInterval = data.shootInterval;
        _currentRange = data.range;

        if (_circleCollider != null)
        {
            _circleCollider.radius = _currentRange;
        }
    }

    /// <summary>由 Platform 在 Instantiate 之后调用</summary>
    public void Initialize(TowerData newData)
    {
        if (newData != null)
        {
            data = newData;
        }

        // 【修改】Start 可能还没跑，这里要确保组件引用已就绪
        if (_circleCollider == null)
        {
            _circleCollider = GetComponent<CircleCollider2D>();
        }

        if (_enemiesInRange == null)
        {
            _enemiesInRange = new List<Enemy>();
        }

        if (_projectilePool == null)
        {
            _projectilePool = GetComponent<ObjectPooler>();
        }

        InitRuntimeStats();
        isUpgraded = false;

        _shootTimer = _currentShootInterval;
    }

    /// <summary>升级：伤害翻倍、射速翻倍，只能升一次</summary>
    public bool Upgrade(TowerData upgradeData)
    {
        if (isUpgraded)
        {
            Debug.Log("这座炮塔已经升级过了喵！(>_<)");
            return false;
        }

        if (upgradeData == null)
        {
            Debug.LogError("升级数据为空喵！");
            return false;
        }

        _currentDamage *= upgradeData.damageMultiplier;
        _currentShootInterval *= upgradeData.shootIntervalMultiplier;

        isUpgraded = true;

        Debug.Log($"升级完成！伤害 {_currentDamage}，射击间隔 {_currentShootInterval} 喵~");
        return true;
    }

    private void Update()
    {
        // 【新增】data 未就绪时不执行，防止空引用
        if (data == null || _enemiesInRange == null)
            return;

        UpdateTurretRotation();

        _shootTimer -= Time.deltaTime;
        if (_shootTimer <= 0)
        {
            _shootTimer = _currentShootInterval;
            Shoot();
        }
    }

    private void UpdateTurretRotation()
    {
        if (turret == null) return;

        Enemy target = GetTarget();
        if (target == null) return;

        Vector2 direction = (Vector2)target.transform.position - (Vector2)turret.position;

        if (direction == Vector2.zero) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + turretOffsetAngle;

        turret.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private Enemy GetTarget()
    {
        if (_enemiesInRange == null || _enemiesInRange.Count == 0)
            return null;

        return _enemiesInRange[0];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();

            if (enemy != null && _enemiesInRange != null && !_enemiesInRange.Contains(enemy))
            {
                _enemiesInRange.Add(enemy);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();

            if (enemy != null && _enemiesInRange != null && _enemiesInRange.Contains(enemy))
            {
                _enemiesInRange.Remove(enemy);
            }
        }
    }

    private void Shoot()
    {
        _enemiesInRange.RemoveAll(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
        Enemy target = GetTarget();
        if (target == null) return;

        if (_projectilePool == null) return;

        GameObject projectile = _projectilePool.GetPooledObject();
        if (projectile == null) return;

        projectile.transform.position = firePoint.position;
        projectile.SetActive(true);

        Vector2 shootDirection = ((Vector2)target.transform.position - (Vector2)firePoint.position).normalized;

        projectile.GetComponent<Projectile>().Shoot(data, shootDirection);
    }

    private void OnDrawGizmos()
    {
        if (data != null)
        {
            Gizmos.DrawWireSphere(transform.position, data.range);
        }
    }

    private void HandleEnemyDestroyed(Enemy enemy)
    {
        if (_enemiesInRange != null)
        {
            _enemiesInRange.Remove(enemy);
        }
    }
    
}
