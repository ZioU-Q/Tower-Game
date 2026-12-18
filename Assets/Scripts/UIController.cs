
using System;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [Header("顶部信息栏")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text LivesText;
    [SerializeField] private TMP_Text ResourcesText;
    [SerializeField] private GameObject noResourcesText;

    [Header("建造面板")]
    [SerializeField] private GameObject towerPanel;
    [SerializeField] private GameObject towerCardPrefab;
    [SerializeField] private Transform cardsContainer;
    [SerializeField] private TowerData[] towers;

    [Header("升级 / 移除面板")]
    [SerializeField] private GameObject levelUpAndRemovePanel;
    [SerializeField] private TMP_Text upgradeInfoText;
    [SerializeField] private Button levelUpButton;

    [Header("其他面板")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject WinPanel;
    [SerializeField] private GameObject warningPanel;

    [Header("=== 加速按钮 ===")]
    [SerializeField] private Button speed1Button;
    [SerializeField] private Button speed2Button;
    [SerializeField] private Button speed3Button;

    [SerializeField] private CanvasGroup warningCanvasGroup;
    [SerializeField] private float showDuration = 3f;

    [Header("闪烁设置")]
    [SerializeField] private float blinkSpeed = 6f;
    [SerializeField] private float minAlpha = 0.2f;
    [SerializeField] private float maxAlpha = 1f;

    private bool _isGameEnded = false;

    private List<GameObject> activeCards = new List<GameObject>();

    private Platform _currentPlatform;
    private bool _isGamePaused = false;
    private bool _isLevelUpPanelOpen = false;

    private bool isBlinking = false;

    private void OnEnable()
    {
        Spawner.OnwaveChanged += UpdateWaveText;
        GameManager.OnLivesChanged += UpdateLivesText;
        GameManager.OnResourcesChanged += UpdateResourcesText;
        Platform.OnPlatformClicked += HandlePlatformClicked;
        TowerCard.OnTowerSelected += HandleTowerSelected;
        Platform.OnTowerPlatformClicked += HandleTowerPlatformClicked;
        Spawner.OnAllWavesCleared += ShowWinPanel;
        Spawner.OnBossWaveWarning += ShowWarning;
    }

    private void OnDisable()
    {
        Spawner.OnwaveChanged -= UpdateWaveText;
        GameManager.OnLivesChanged -= UpdateLivesText;
        GameManager.OnResourcesChanged -= UpdateResourcesText;
        Platform.OnPlatformClicked -= HandlePlatformClicked;
        TowerCard.OnTowerSelected -= HandleTowerSelected;
        Platform.OnTowerPlatformClicked -= HandleTowerPlatformClicked;
        Spawner.OnAllWavesCleared -= ShowWinPanel;
        Spawner.OnBossWaveWarning -= ShowWarning;
    }

    private void Start()
    {
        speed1Button.onClick.AddListener(() => SetGameSpeed(0.2f));
        speed2Button.onClick.AddListener(() => SetGameSpeed(1f));
        speed3Button.onClick.AddListener(() => SetGameSpeed(2f));
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    private void UpdateWaveText(int currentWave)
    {
        waveText.text = $"Wave:{currentWave + 1}";
    }

    private void UpdateLivesText(int currentLives)
    {
        LivesText.text = $"Lives:{currentLives}";

        if (currentLives <= 0)
        {
            ShowGameOver();
        }
    }

    private void UpdateResourcesText(int currentResources)
    {
        ResourcesText.text = $"Gold:{currentResources}";
    }

    private void HandlePlatformClicked(Platform platform)
    {
        _currentPlatform = platform;
        ShowTowerPanel();
    }

    private void ShowTowerPanel()
    {
        if (_isLevelUpPanelOpen || _isGamePaused)
            return;

        towerPanel.SetActive(true);
        Platform.towerPanelOpen = true;
        GameManager.Instance.SetTimeScale(0f);
        PopulateTowerCards();
    }

    public void HideTowerPanel()
    {
        towerPanel.SetActive(false);
        Platform.towerPanelOpen = false;
        GameManager.Instance.SetTimeScale(GameManager.Instance.GameSpeed);
    }

    private void PopulateTowerCards()
    {
        foreach (var card in activeCards)
        {
            Destroy(card);
        }
        activeCards.Clear();

        foreach (var data in towers)
        {
            GameObject cardGameObject = Instantiate(towerCardPrefab, cardsContainer);
            TowerCard card = cardGameObject.GetComponent<TowerCard>();
            card.Initiakize(data);
            activeCards.Add(cardGameObject);
        }
    }

    private void HandleTowerSelected(TowerData towerData)
    {
        Debug.Log($"【1】收到塔卡点击：{towerData.name}，当前金币={GameManager.Instance.Resources}，平台={(_currentPlatform == null ? "null" : _currentPlatform.name)}");

        if (GameManager.Instance.Resources >= towerData.cost)
        {
            Debug.Log("【2】金币足够，准备扣钱建造");
            GameManager.Instance.SpendResources(towerData.cost);
            if (_currentPlatform != null)
            {
                _currentPlatform.PlaceTower(towerData);
            }
            HideTowerPanel();
            Debug.Log("【3】HideTowerPanel 已调用");
        }
        else
        {
            Debug.Log("【4】金币不足，闪烁提示");
            if (!isBlinking)
            {
                StartCoroutine(ShowNoResourcesMessage());
            }
        }
    }

    private void HandleTowerPlatformClicked(Platform platform)
    {
        _currentPlatform = platform;
        ShowLevelUpAndRemovePanel();
    }

    public void ShowLevelUpAndRemovePanel()
    {
        if (towerPanel.activeSelf || _isGamePaused)
            return;

        if (_currentPlatform == null || !_currentPlatform.HasTower)
            return;

        levelUpAndRemovePanel.SetActive(true);
        _isLevelUpPanelOpen = true;
        Platform.towerPanelOpen = true;
        GameManager.Instance.SetTimeScale(0f);

        RefreshLevelUpPanel();
    }

    public void HideLevelUpAndRemovePanel()
    {
        levelUpAndRemovePanel.SetActive(false);
        _isLevelUpPanelOpen = false;
        Platform.towerPanelOpen = false;
        GameManager.Instance.SetTimeScale(GameManager.Instance.GameSpeed);
    }

    private void RefreshLevelUpPanel()
    {
        if (_currentPlatform == null || upgradeInfoText == null)
            return;

        TowerData data = _currentPlatform.TowerData;
        if (data == null)
            return;

        if (_currentPlatform.IsUpgraded)
        {
            upgradeInfoText.text = "Max!";
            if (levelUpButton != null) levelUpButton.gameObject.SetActive(false);
        }
        else
        {
            float newDamage = data.damage * data.damageMultiplier;
            float newInterval = data.shootInterval * data.shootIntervalMultiplier;

            upgradeInfoText.text =
                $"damage: {data.damage} → {newDamage}\n" +
                $"f: {data.shootInterval} → {newInterval}";

            if (levelUpButton != null) levelUpButton.gameObject.SetActive(true);
        }
    }

    public void LevelUp()
    {
        if (_currentPlatform == null)
            return;

        if (_currentPlatform.IsUpgraded)
        {
            Debug.Log("这座炮塔已经升级过了喵！(>_<)");
            if (!isBlinking)
            {
                StartCoroutine(ShowNoResourcesMessage());
            }
            return;
        }

        TowerData data = _currentPlatform.TowerData;
        if (data == null)
        {
            Debug.LogError("平台没有配置 TowerData，无法升级喵！");
            return;
        }

        if (GameManager.Instance.Resources < data.upgradeCost)
        {
            if (!isBlinking)
            {
                StartCoroutine(ShowNoResourcesMessage());
            }
            return;
        }

        GameManager.Instance.SpendResources(data.upgradeCost);
        _currentPlatform.UpgradeTower();

        RefreshLevelUpPanel();
        HideLevelUpAndRemovePanel();
    }

    public void RemoveTower()
    {
        if (_currentPlatform == null)
            return;

        _currentPlatform.RemoveTower();
        HideLevelUpAndRemovePanel();
    }

    private IEnumerator ShowNoResourcesMessage()
    {
        isBlinking = true;
        noResourcesText.SetActive(true);

        for (int i = 0; i < 3; i++)
        {
            noResourcesText.SetActive(false);
            yield return new WaitForSecondsRealtime(0.15f);

            noResourcesText.SetActive(true);
            yield return new WaitForSecondsRealtime(0.3f);
        }

        noResourcesText.SetActive(false);
        isBlinking = false;
    }

    private void SetGameSpeed(float timeScale)
    {
        GameManager.Instance.SetTimeScale(timeScale);
    }

    public void TogglePause()
    {
        if (towerPanel.activeSelf || _isLevelUpPanelOpen)
            return;

        if (_isGamePaused)
        {
            pausePanel.SetActive(false);
            _isGamePaused = false;
            GameManager.Instance.SetTimeScale(GameManager.Instance.GameSpeed);
        }
        else
        {
            pausePanel.SetActive(true);
            _isGamePaused = true;
            GameManager.Instance.SetTimeScale(0f);
        }
    }

    public void Restart()
    {
        _isGameEnded = false;
        GameManager.Instance.SetTimeScale(1f);
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void GoToMainMenu()
    {
        GameManager.Instance.SetTimeScale(1f);
        SceneManager.LoadScene("MainMenu");
    }

    private void ShowGameOver()
    {
        if (_isGameEnded) return;
        _isGameEnded = true;

        if (_isLevelUpPanelOpen)
            HideLevelUpAndRemovePanel();

        gameOverPanel.SetActive(true);
        GameManager.Instance.SetTimeScale(0f);
    }

    private void ShowWinPanel()
    {
        if (_isGameEnded) return;
        _isGameEnded = true;

        if (WinPanel == null)
        {
            Debug.LogError("WinPanel 未赋值！");
            return;
        }

        if (_isLevelUpPanelOpen)
            HideLevelUpAndRemovePanel();

        WinPanel.SetActive(true);
        GameManager.Instance.SetTimeScale(0f);
    }

    public void GoToNextScene()
    {
        GameManager.Instance.SetTimeScale(1f);

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("已经是最后一关喵~ 返回主菜单");
            GoToMainMenu();
            return;
        }

        SceneManager.LoadScene(nextIndex);
    }

    private void ShowWarning()
    {
        if (warningPanel == null || warningCanvasGroup == null) return;

        StopAllCoroutines();
        StartCoroutine(ShowBlinkThenHide());
    }

    private IEnumerator ShowBlinkThenHide()
    {
        warningPanel.SetActive(true);

        float elapsed = 0f;
        while (elapsed < showDuration)
        {

            float t = (Mathf.Sin(elapsed * blinkSpeed) + 1f) * 0.5f;
            warningCanvasGroup.alpha = Mathf.Lerp(minAlpha, maxAlpha, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        warningCanvasGroup.alpha = 1f;
        warningPanel.SetActive(false);
    }
}