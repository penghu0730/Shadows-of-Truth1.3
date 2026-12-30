using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    [Header("UI 元件")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI contentText;
    public Image leftPortrait;
    public Image rightPortrait;

    [Header("轉場黑幕設定")]
    public Image fadePanel;           // 拖入全螢幕黑色的 FadePanel
    public float fadeDuration = 1.0f; // 淡入淡出花費的秒數

    [Header("設定")]
    public DialogueData currentDialogue;
    public float typingSpeed = 0.04f; // 每個字出現的間隔秒數

    private int currentIndex = 0;
    private bool isTyping = false;
    private bool isTransitioning = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        // 場景剛開始時，若有關聯黑幕則從全黑慢慢淡入
        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            Color c = fadePanel.color;
            c.a = 1f;
            fadePanel.color = c;
            StartCoroutine(FadeIn());
        }

        if (currentDialogue != null && currentDialogue.lines.Count > 0)
        {
            ShowLine(0);
        }
    }

    void Update()
    {
        // 轉場期間鎖定點擊，避免重複觸發
        bool isMouseClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool isSpacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if (isMouseClicked || isSpacePressed)
        {
            OnNextClicked();
        }
    }

    public void OnNextClicked()
    {
        if (isTyping)
        {
            // 如果還在打字，直接顯示完整句子
            StopCoroutine(typingCoroutine);
            contentText.text = currentDialogue.lines[currentIndex].content;
            isTyping = false;
        }
        else
        {
            // 進入下一句
            currentIndex++;
            if (currentIndex < currentDialogue.lines.Count)
            {
                ShowLine(currentIndex);
            }
            else
            {
                EndDialogue();
            }
        }
    }

    void ShowLine(int index)
    {
        DialogueLine line = currentDialogue.lines[index];
        nameText.text = line.speakerName;

        // 處理左右立繪高亮與變暗（廢墟圖書館核心視覺）
        if (line.isLeftSpeaker)
        {
            leftPortrait.sprite = line.characterSprite;
            leftPortrait.color = Color.white;
            leftPortrait.transform.localScale = Vector3.one * 1.05f;

            rightPortrait.color = new Color(0.4f, 0.4f, 0.4f, 1f);
            rightPortrait.transform.localScale = Vector3.one;
        }
        else
        {
            rightPortrait.sprite = line.characterSprite;
            rightPortrait.color = Color.white;
            rightPortrait.transform.localScale = Vector3.one * 1.05f;

            leftPortrait.color = new Color(0.4f, 0.4f, 0.4f, 1f);
            leftPortrait.transform.localScale = Vector3.one;
        }

        // 啟動打字機效果
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeText(line.content));
    }

    IEnumerator TypeText(string sentence)
    {
        isTyping = true;
        contentText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            contentText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }

    void EndDialogue()
    {
        if (!string.IsNullOrEmpty(currentDialogue.nextSceneName))
        {
            if (fadePanel != null)
            {
                StartCoroutine(FadeOutAndLoadScene(currentDialogue.nextSceneName));
            }
            else
            {
                SceneManager.LoadScene(currentDialogue.nextSceneName);
            }
        }
        else
        {
            Debug.Log("未設定下一個場景名稱，對話結束。");
        }
    }

    // 畫面淡入（黑 -> 透明）
    IEnumerator FadeIn()
    {
        isTransitioning = true;
        float timer = 0f;
        Color c = fadePanel.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            fadePanel.color = c;
            yield return null;
        }

        c.a = 0f;
        fadePanel.color = c;
        isTransitioning = false;
    }

    // 畫面淡出並載入新場景（透明 -> 黑）
    IEnumerator FadeOutAndLoadScene(string sceneName)
    {
        isTransitioning = true;
        float timer = 0f;
        Color c = fadePanel.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadePanel.color = c;
            yield return null;
        }

        c.a = 1f;
        fadePanel.color = c;
        SceneManager.LoadScene(sceneName);
    }
}