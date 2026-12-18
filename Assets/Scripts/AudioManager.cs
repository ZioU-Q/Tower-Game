using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("音乐")]
    [SerializeField] AudioSource musicSource;  

    [Header("UI 滑条（主菜单里拖入）")]
    [SerializeField] Slider musicSlider;

    const string KEY_MUSIC = "Vol_Music";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

       
        float v = PlayerPrefs.GetFloat(KEY_MUSIC, 0.8f);
        if (musicSource != null) musicSource.volume = v;
    }

    void Start()
    {
        
        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(musicSource.volume);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
    }

    void OnDestroy()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
    }

    /// <summary>滑条调用：0~1 线性值</summary>
    public void SetMusicVolume(float value)
    {
        if (musicSource != null) musicSource.volume = value;
        PlayerPrefs.SetFloat(KEY_MUSIC, value);
        PlayerPrefs.Save();
    }

    public float MusicVolume => musicSource != null ? musicSource.volume : 1f;
}