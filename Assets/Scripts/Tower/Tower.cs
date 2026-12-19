using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData data;
    [SerializeField] private Transform firePoint;

    private CircleCollider2D _circleCollider;
    private List<Enemy> _enemiesInRange;
    private ObjectPooler _projectilePool;

    private float _shootTimer;

    [SerializeField] private bool isUpgraded = false;

    private float _currentDamage;
    private float _currentShootInterval;
    private float _currentRange;

    public bool IsUpgraded => isUpgraded;

    [Header("升级外观")]
    [Tooltip("升级后要替换的新贴图（留空则不换图）")]
    [SerializeField] private Sprite upgradedSprite;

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
        if (firePoint == null)
        {
            firePoint = transform;
        }

        _circleCollider = GetComponent<CircleCollider2D>();

        _enemiesInRange = new List<Enemy>();
        _projectilePool = GetComponent<ObjectPooler>();

        if (data != null)
        {
            InitRuntimeStats();
            _shootTimer = _currentShootInterval;
        }
        else
        {
            _shootTimer = 0f;
        }
    }

    private void InitRuntimeStats()
    {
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

    public void Initialize(TowerData newData)
    {
        if (newData != null)
        {
            data = newData;
        }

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

        ApplyUpgradeVisuals();

        Debug.Log($"升级完成！伤害 {_currentDamage}，射击间隔 {_currentShootInterval} 喵~");
        return true;
    }

    private void ApplyUpgradeVisuals()
    {
        if (upgradedSprite != null)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = upgradedSprite;
            }
            else
            {
                Debug.LogWarning("Tower 身上没有 SpriteRenderer，无法换塔身贴图喵！");
            }
        }
    }

    private void Update()
    {
        if (data == null || _enemiesInRange == null)
            return;

        _shootTimer -= Time.deltaTime;
        if (_shootTimer <= 0)
        {
            _shootTimer = _currentShootInterval;
            Shoot();
        }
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