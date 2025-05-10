using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Scroll")]
    public GameObject ScrollScreen;
    public TextMeshProUGUI ScrollText;
    public Image CharacterImage;

    [Header("News")]
    public GameObject NewsScreen;
    public TextMeshProUGUI NewsDayText;
    public TextMeshProUGUI NewsConsequenceText;

    [Header("Speech Bubble")]
    public TextMeshProUGUI BubbleText;
    public float TextSpeed;


    public Image BlackScreenImage;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(transform.parent);
        }
        Instance = this;
    }

    public void SetGameScreen(CharacterData data)
    {
        CharacterImage.sprite = data.Sprite;
        ScrollText.text = data.PaperText;
        SetSpeechBubble(data.OpeningDialogue);
    }

    public void SetNewsScreen(bool on, int day = 0, string consequences = "")
    {
        NewsScreen.SetActive(on);
        NewsDayText.text = day.ToString();
        NewsConsequenceText.text = consequences;
    }
    public void SetBlackScreen(float opacity)
    {
        BlackScreenImage.color = new Color(0, 0, 0, opacity);
    }
    public void SetSpeechBubble(string sentence)
    {
        StopAllCoroutines();
        StartCoroutine(TypeSpeech(sentence));
    }
    IEnumerator TypeSpeech(string sentence)
    {
        yield return new WaitForSeconds(0.5f);
        foreach (var c in sentence.ToCharArray())
        {
            BubbleText.text += c;
            yield return new WaitForSeconds(TextSpeed);
        }
    }


    //SCROLL

    public void OpenScroll()
    {
        ScrollScreen.SetActive(true);
    }
    public void CloseScroll()
    {
        ScrollScreen.SetActive(false);
    }
}
