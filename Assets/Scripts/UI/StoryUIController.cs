using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 实现 IPointerClickHandler 接口，接收 UI 点击事件
public class StoryUIController : MonoBehaviour, IPointerClickHandler
{
    [Header("UI 引用")]
    [SerializeField] private GameObject storyPanel;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private TextMeshProUGUI storyText;
    [SerializeField] private GameObject nextHint;

    [Header("剧情场景列表")]
    [SerializeField] private StorySceneData[] scenes;

    [Header("设置")]
    [Tooltip("点击时是否直接显示完整文字（跳过打字）")]
    [SerializeField] private bool skipTypingOnClick = true;

    private int _currentSceneIndex;
    private bool _isTyping;
    private bool _isTypingFinished;
    private Coroutine _typeCoroutine;

    private void Start()
    {
        if (storyPanel != null) storyPanel.SetActive(true);
        _currentSceneIndex = -1;
        ShowNextScene();
    }

    // 【改动】删除了 Update 方法，改用 OnPointerClick 接收点击
    // 不再依赖 Input.GetMouseButtonDown，兼容新 Input System

    /// <summary>
    /// 【新增】UI 点击回调，由 EventSystem 自动调用
    /// 点击 StoryPanel 上任意可射线检测的 UI 元素都会触发
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        OnClickScreen();
    }

    private void OnClickScreen()
    {
        // 正在打字中 → 直接显示完整文字
        if (_isTyping && skipTypingOnClick)
        {
            StopTyping();
            return;
        }

        // 打字已完成 → 切下一场景
        if (_isTypingFinished)
        {
            ShowNextScene();
        }
    }

    private void ShowNextScene()
    {
        _currentSceneIndex++;

        // 剧情播完
        if (_currentSceneIndex >= scenes.Length)
        {
            OnStoryFinished();
            return;
        }

        StorySceneData scene = scenes[_currentSceneIndex];

        // 换背景
        if (backgroundImage != null && scene.background != null)
        {
            backgroundImage.sprite = scene.background;
        }

        // 隐藏"点击继续"提示
        if (nextHint != null) nextHint.SetActive(false);

        // 开始打字
        _isTypingFinished = false;
        _typeCoroutine = StartCoroutine(TypeText(scene));
    }

    private IEnumerator TypeText(StorySceneData scene)
    {
        _isTyping = true;

        if (storyText != null)
        {
            storyText.text = "";

            foreach (char c in scene.text)
            {
                storyText.text += c;
                yield return new WaitForSeconds(scene.typeSpeed);
            }
        }
        else
        {
            yield return null;
        }

        _isTyping = false;
        _isTypingFinished = true;

        // 显示"点击继续"提示
        if (nextHint != null) nextHint.SetActive(true);
    }

    private void StopTyping()
    {
        if (_typeCoroutine != null)
        {
            StopCoroutine(_typeCoroutine);
            _typeCoroutine = null;
        }

        // 直接把当前场景文字填满
        StorySceneData scene = scenes[_currentSceneIndex];
        if (storyText != null) storyText.text = scene.text;

        _isTyping = false;
        _isTypingFinished = true;

        if (nextHint != null) nextHint.SetActive(true);
    }

    private void OnStoryFinished()
    {
        Debug.Log("剧情播放完毕喵~");

        

        SceneManager.LoadScene("Level 1");
    }
}