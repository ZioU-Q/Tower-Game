using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("追踪设置（仅勾选后生效）")]
    [Tooltip("是否开启追踪（普通子弹不勾，火箭弹勾上）")]
    [SerializeField] private bool useHoming = false;

    [Tooltip("敌人的Tag")]
    [SerializeField] private string enemyTag = "Enemy";

    [Tooltip("索敌半径")]
    [SerializeField] private float searchRadius = 10f;

    [Tooltip("贴图朝向修正（弹头没对准飞行方向就调这个）")]
    [SerializeField] private float spriteOffsetAngle = 0f;

    private TowerData _data;
    private Vector3 _shootDirection;
    private float _projectileDuration;
    private Transform _target; // 追踪目标

    private void Update()
    {
        if (_projectileDuration <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        _projectileDuration -= Time.deltaTime;

        if (useHoming)
        {
            HomingMove();
        }
        else
        {
            StraightMove();
        }
    }

    private void StraightMove()
    {
        transform.position += new Vector3(_shootDirection.x, _shootDirection.y, 0)
                              * _data.projectileSpeed * Time.deltaTime;
    }

    private void HomingMove()
    {
        // 如果还没锁定目标，或者目标已经死了（被销毁），就重新找
        if (_target == null)
        {
            FindFirstTarget();
        }

        Vector2 moveDir;

        if (_target != null)
        {
            // 1. 计算朝向目标中心的方向
            Vector2 toTarget = (Vector2)_target.position - (Vector2)transform.position;

            // 2. 瞬间转向，直接朝向目标中心
            float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg + spriteOffsetAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            // 3. 朝当前正前方（弹头方向）飞行
            moveDir = transform.right;
        }
        else
        {
            // 没找到目标，保持原方向直飞
            moveDir = _shootDirection;
        }

        transform.position += (Vector3)moveDir * _data.projectileSpeed * Time.deltaTime;
    }

    /// <summary>
    /// 锁定第一个碰到的敌人
    /// </summary>
    private void FindFirstTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, searchRadius);

        foreach (var hit in hits)
        {
            if (hit.CompareTag(enemyTag))
            {
                _target = hit.transform;
                break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(enemyTag))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(_data.damage);
            }

            _target = null;
            gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        _target = null;
    }

    public void Shoot(TowerData data, Vector3 shootDirection)
    {
        _data = data;
        _shootDirection = shootDirection;
        _projectileDuration = _data.projectileDuration;

        // 【核心修改】无论是不是追踪弹，出生瞬间都立刻对准敌人/发射方向
        if (useHoming)
        {
            // 火箭弹：出生瞬间立刻找目标，并把头部对准它
            FindFirstTarget();

            if (_target != null)
            {
                Vector2 toTarget = (Vector2)_target.position - (Vector2)transform.position;
                float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg + spriteOffsetAngle;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
            else
            {
                // 万一出生瞬间没找到目标，先朝向炮管方向
                float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg + spriteOffsetAngle;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
        else
        {
            // 普通子弹：直接朝向发射方向
            float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg + spriteOffsetAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (useHoming)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, searchRadius);
        }
    }
}