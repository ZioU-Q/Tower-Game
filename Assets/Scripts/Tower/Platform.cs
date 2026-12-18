using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class Platform : MonoBehaviour
{
    public static event Action<Platform> OnPlatformClicked;
    public static event Action<Platform> OnTowerPlatformClicked;   
    [SerializeField] private LayerMask platformLayerMask;
    public static bool towerPanelOpen { get; set; } = false;

   
    [SerializeField] private bool hasTower = false;

    
    [SerializeField] private TowerData towerData;
    private GameObject towerInstance;
    private Tower towerComp;

    
    public bool HasTower => hasTower || towerInstance != null;
    public bool IsUpgraded => towerComp != null && towerComp.IsUpgraded;
    public TowerData TowerData => towerData;

    private void Update()
    {
        if (towerPanelOpen || Time.timeScale == 0f)
            return;
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D raycastHit = Physics2D.Raycast(worldPoint, Vector2.zero, Mathf.Infinity, platformLayerMask);

            if (raycastHit.collider != null)
            {
                Platform platform = raycastHit.collider.GetComponent<Platform>();
                if (platform != null)
                {
                    
                    if (platform.HasTower)
                    {
                        OnTowerPlatformClicked?.Invoke(platform);
                    }
                    else
                    {
                        OnPlatformClicked?.Invoke(platform);
                    }
                }
            }
        }
    }

    public void PlaceTower(TowerData data)
    {
        
        if (HasTower)
        {
            Debug.Log("这个平台上已经有炮塔了喵！(>_<)");
            return;
        }

        if (data == null || data.prefab == null)
        {
            Debug.LogError("TowerData 或 prefab 为空，无法建造喵！");
            return;
        }

        towerData = data;
        towerInstance = Instantiate(data.prefab, transform.position, Quaternion.identity, transform);
        towerComp = towerInstance.GetComponent<Tower>();

        if (towerComp != null)
        {
            towerComp.Initialize(data);
        }

        
        hasTower = true;
    }

    /// <summary>升级炮塔（扣钱由 UIController 负责）</summary>
    public bool UpgradeTower()
    {
        if (!HasTower || towerComp == null)
        {
            Debug.Log("这个平台上没有炮塔，无法升级喵~");
            return false;
        }

        if (towerData == null)
        {
            Debug.LogError("平台没有 towerData，无法升级喵！");
            return false;
        }

        return towerComp.Upgrade(towerData);
    }

    /// <summary>移除炮塔，平台恢复可建造状态</summary>
    public void RemoveTower()
    {
        if (!HasTower)
        {
            Debug.Log("这个平台上没有炮塔可以移除喵~");
            return;
        }

        if (towerInstance != null)
        {
            Destroy(towerInstance);
        }

        towerInstance = null;
        towerComp = null;
        hasTower = false;

        Debug.Log("炮塔已移除喵~");
    }
}