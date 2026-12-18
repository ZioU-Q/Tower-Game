using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialog : MonoBehaviour
{
    [Header("对话框 UI")]
    [SerializeField] private GameObject dialogPanel;
    [SerializeField] private TMP_Text dialogText;      
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("对话内容")]
    [TextArea(2, 5)]
    [SerializeField] private string[] dialogLines;

    [Header("动画参数")]
    [SerializeField] private float fadeInTime = 0.5f;
    [SerializeField] private float showTime = 2f;
    [SerializeField] private float fadeOutTime = 2f;

    private int currentIndex = 0;
    private Coroutine currentRoutine;  

    private void OnEnable()
    {
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }
    }

    private void OnMouseDown()
    {
        
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }
        currentRoutine = StartCoroutine(ShowDialog());
    }

    private IEnumerator ShowDialog()
    {
        
        if (dialogLines != null && dialogLines.Length > 0)
        {
            dialogText.text = dialogLines[currentIndex];
        }

       
        dialogPanel.SetActive(true);
        yield return StartCoroutine(Fade(0f, 1f, fadeInTime));

        
        yield return new WaitForSeconds(showTime);

        
        yield return StartCoroutine(Fade(1f, 0f, fadeOutTime));

       
        dialogPanel.SetActive(false);
        currentIndex = (currentIndex + 1) % dialogLines.Length;
        currentRoutine = null;
    }

    private IEnumerator Fade(float start, float end, float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, end, timer / duration);
            yield return null;
        }
        canvasGroup.alpha = end;
    }
}