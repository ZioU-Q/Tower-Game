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
        _circleCollider.radius = data.range;

        _enemiesInRange = new List<Enemy>();
        _projectilePool = GetComponent<ObjectPooler>();

        _shootTimer = data.shootInterval;
    }

    private void Update()
    {
        UpdateTurretRotation();

        _shootTimer -= Time.deltaTime;
        if (_shootTimer <= 0)
        {
            _shootTimer = data.shootInterval;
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

            if (enemy != null && !_enemiesInRange.Contains(enemy))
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

            if (enemy != null && _enemiesInRange.Contains(enemy))
            {
                _enemiesInRange.Remove(enemy);
            }
        }
    }

    private void Shoot()
    {
        Enemy target = GetTarget();
        if (target == null) return;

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
        _enemiesInRange.Remove(enemy);
    }
}