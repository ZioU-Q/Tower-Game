using TMPro;
using UnityEngine;

public class UIController:MonoBehaviour
{
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text LivesText;
    [SerializeField] private TMP_Text ResourcesText;
    private void OnEnable()
    {
        Spawner.OnwaveChanged += UpdateWaveText;
        GameManager.OnLivesChanged += UpdateLivesText;
        GameManager.OnResourcesChanged += UpdateResourcesText;
    }

    private void OnDisable()
    {
        Spawner.OnwaveChanged -= UpdateWaveText;
        GameManager.OnLivesChanged -= UpdateLivesText;
        GameManager.OnResourcesChanged -= UpdateResourcesText;
    }

    private void UpdateWaveText(int currentWave)
    {
        waveText.text = $"Wave:{currentWave+1}";
    }

    private void UpdateLivesText(int currentLives)
    {
        LivesText.text = $"Lives:{currentLives}";
    }
    private void UpdateResourcesText(int currentResources)
    {
        ResourcesText.text = $"Gold:{currentResources}";
    }
}
