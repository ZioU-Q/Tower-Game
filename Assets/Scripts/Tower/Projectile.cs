using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("火焰设置（仅勾选后生效）")]
    [Tooltip("是否附加灼烧效果（勾选后命中敌人会附加3秒持续伤害）")]
    [SerializeField] private bool useFire = false;

    [Tooltip("灼烧持续时间（秒）")]
    [SerializeField] private float burnDuration = 3f;

    [Tooltip("灼烧每秒伤害")]
    [SerializeField] private float burnDamagePerSecond = 0.5f;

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
    private Transform _target; 

    
    private float _damageOverride;
    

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
        
        if (_target == null)
        {
            FindFirstTarget();
        }

        Vector2 moveDir;

        if (_target != null)
        {
            
            Vector2 toTarget = (Vector2)_target.position - (Vector2)transform.position;

            
            float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg + spriteOffsetAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            
            moveDir = transform.right;
        }
        else
        {
            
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
               
                enemy.TakeDamage(GetFinalDamage());
                
            }
            if (useFire)
            {
                enemy.ApplyBurn(burnDuration, burnDamagePerSecond);
            }

            _target = null;
            gameObject.SetActive(false);
        }
    }

   
    /// <summary>
    /// 优先使用炮塔传入的覆盖伤害（升级后的伤害），否则回退到数据表数值
    /// </summary>
    private float GetFinalDamage()
    {
        return _damageOverride > 0f ? _damageOverride : _data.damage;
    }

    // =============================================================

    private void OnDisable()
    {
        _target = null;
        
        
    }

    /// <summary>
    /// 发射子弹
    /// </summary>
    /// <param name="data">炮塔数据</param>
    /// <param name="shootDirection">发射方向</param>
    /// <param name="damageOverride">伤害覆盖（炮塔升级后传入实际伤害，不传则用 data.damage）</param>
    public void Shoot(TowerData data, Vector3 shootDirection, float damageOverride = 0f)
    {
        _data = data;
        _shootDirection = shootDirection;
        _projectileDuration = _data.projectileDuration;
        _damageOverride = damageOverride;   
        
        if (useHoming)
        {
            
            FindFirstTarget();

            if (_target != null)
            {
                Vector2 toTarget = (Vector2)_target.position - (Vector2)transform.position;
                float angle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg + spriteOffsetAngle;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
            else
            {
                
                float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg + spriteOffsetAngle;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
        else
        {
            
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