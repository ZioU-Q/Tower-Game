using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Scriptable Objects/TowerData")]
public class TowerData : ScriptableObject
{
    [Header("战斗数值")]
    public float range;
    public float shootInterval;
    public float projectileSpeed;
    public float projectileDuration;
    public float projectileSize;
    public float damage;

    [Header("基础信息")]
    public int cost;
    public Sprite sprite;
    public GameObject prefab;

    [Header("升级配置")]
    [Tooltip("升级花费")]
    public int upgradeCost = 100;

    [Tooltip("升级后伤害倍率，2 = 翻倍")]
    public float damageMultiplier = 2f;

    [Tooltip("升级后射击间隔倍率，0.5 = 射速翻倍")]
    public float shootIntervalMultiplier = 0.5f;
}