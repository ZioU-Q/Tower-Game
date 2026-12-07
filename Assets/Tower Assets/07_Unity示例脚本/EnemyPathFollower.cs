using System;
using UnityEngine;

/// <summary>
/// 让敌人沿一串路径点匀速移动（塔防最常用的"走路"逻辑）。
///
/// 用法：
/// 1. 场景里建一个空物体 Path，下面按行进顺序建若干子物体 Waypoint0、Waypoint1……
/// 2. 敌人物体挂上本脚本，把这些 Waypoint 拖进 Waypoints 数组。
/// 3. 贴图默认朝右时 rotationOffset 填 0；贴图默认朝上时填 -90。
/// </summary>
public class EnemyPathFollower : MonoBehaviour
{
    [Header("路径")]
    [Tooltip("按行进顺序排列的路径点，必须是同一个父物体下的子物体或场景里的空物体")]
    public Transform[] waypoints;

    [Header("移动")]
    [Tooltip("每秒移动的世界单位数")]
    public float speed = 2f;

    [Tooltip("距离路径点多近算到达")]
    public float reachDistance = 0.05f;

    [Tooltip("是否根据行进方向旋转贴图")]
    public bool rotateToDirection = true;

    [Tooltip("贴图默认朝上时填 -90，默认朝右时填 0")]
    public float rotationOffset = 0f;

    [Header("到达终点")]
    [Tooltip("到达最后一个路径点后销毁自己（不勾就是停下并禁用脚本）")]
    public bool destroyOnArrive = true;

    /// <summary>到达终点时触发，可以接"扣基地血量"</summary>
    public event Action onReachEnd;

    int _index;
    Vector3 _target;

    void Start()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning(name + "：没有设置路径点，脚本已禁用。", this);
            enabled = false;
            return;
        }

        _index = 0;
        _target = waypoints[0].position;
        transform.position = _target;
    }

    void Update()
    {
        Vector3 pos = transform.position;
        Vector3 delta = _target - pos;
        float step = speed * Time.deltaTime;

        if (delta.magnitude <= Mathf.Max(step, reachDistance))
        {
            // 到点了：吸附 + 换下一个目标
            transform.position = _target;
            _index++;

            if (_index >= waypoints.Length)
            {
                ReachEnd();
                return;
            }

            _target = waypoints[_index].position;
            return;
        }

        pos += delta.normalized * step;
        transform.position = pos;

        if (rotateToDirection)
        {
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle + rotationOffset);
        }
    }

    void ReachEnd()
    {
        enabled = false;

        if (onReachEnd != null) onReachEnd.Invoke();

        if (destroyOnArrive) Destroy(gameObject);
    }

    // 在 Scene 视图里把路径画出来，方便调
    void OnDrawGizmosSelected()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;

            Gizmos.DrawWireSphere(waypoints[i].position, 0.15f);
            if (i + 1 < waypoints.Length && waypoints[i + 1] != null)
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }
    }
}
