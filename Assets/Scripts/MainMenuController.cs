using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject audioAdjustPanel;

    [Header("音频混合器")]
    public AudioMixer audioMixer;

    [Header("滑条")]
    public Slider musicSlider;
    public Slider sfxSlider;
    

    private const string KEY_MUSIC = "Vol_Music";
    private const string KEY_SFX = "Vol_SFX";
   

    private void Start()
    {
        // 游戏启动时默认隐藏音效面板
        if (audioAdjustPanel != null)
            audioAdjustPanel.SetActive(false);

        // 1. 读取存档（默认 0.8）
        float music = PlayerPrefs.GetFloat(KEY_MUSIC, 0.8f);
        float sfx = PlayerPrefs.GetFloat(KEY_SFX, 1.0f);
        

        // 2. 用 WithoutNotify 赋值，避免触发回调造成死循环/覆盖
        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);
        

        // 3. 应用一次当前音量
        ApplyMusic(music);
        ApplySfx(sfx);
       

        // 4. 注册监听（放在读取之后）
        musicSlider.onValueChanged.AddListener(ApplyMusic);
        sfxSlider.onValueChanged.AddListener(ApplySfx);
        
    }

    // 打开音效调节面板
    public void OpenAudioPanel()
    {
        if (audioAdjustPanel != null)
            audioAdjustPanel.SetActive(true);
    }

    // 关闭音效调节面板
    public void CloseAudioPanel()
    {
        if (audioAdjustPanel != null)
            audioAdjustPanel.SetActive(false);
    }

    // 一键切换（开?关），适合绑定 ESC 键或同一个按钮
    public void ToggleAudioPanel()
    {
        if (audioAdjustPanel != null)
            audioAdjustPanel.SetActive(!audioAdjustPanel.activeSelf);
    }

    public void StartNewgame()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        musicSlider.onValueChanged.RemoveListener(ApplyMusic);
        sfxSlider.onValueChanged.RemoveListener(ApplySfx);
        
    }

    private void ApplyMusic(float v) => SetVol("MusicVolume", v, KEY_MUSIC);
    private void ApplySfx(float v) => SetVol("SFXVolume", v, KEY_SFX);
    

    private void SetVol(string param, float linear, string key)
    {
        // 线性 0~1 转分贝；0 必须给一个很小的负数，否则 log10(0) = -Infinity
        float db = linear <= 0.0001f ? -80f : Mathf.Log10(linear) * 20f;
        audioMixer.SetFloat(param, db);
        PlayerPrefs.SetFloat(key, linear);
        PlayerPrefs.Save();
    }


}