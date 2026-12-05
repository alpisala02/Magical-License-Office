using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    [Header("Scroll")]
    public GameObject ScrollScreen;
    public GameObject ScrollButtons;
    public GameObject ScrollObj;
    public GameObject ScrollContent;
    public TextMeshProUGUI ScrollText;
    public TextMeshProUGUI RequestedSpellText;
    public TextMeshProUGUI CharacterNameText;
    public Image ConfirmHandImage;
    public Sprite ConfirmHandInitialSprite;
    public Image CancelHandImage;
    public Sprite CancelHandInitialSprite;
    public GameObject KingdomLogo;

    [Header("Characters")]
    public Image CharacterImage;
    public float CharacterDuration;

    [Header("News")]
    public GameObject NewsScreen;
    public TextMeshProUGUI NewsDayText;
    public TextMeshProUGUI NewsConsequenceText;

    [Header("Speech Bubble")]
    public GameObject BubbleImage;
    public TextMeshProUGUI BubbleText;
    public float TextSpeed;


    public Image BlackScreenImage;
    private Coroutine speechCoroutine;
    public void SetGameScreen(CharacterData data)
    {
        if (speechCoroutine != null)
        {
            StopCoroutine(speechCoroutine);
            speechCoroutine = null;
        }
        if (data.Name == "Judas") 
            KingdomLogo.SetActive(true);
        else
            KingdomLogo.SetActive(false);

        BubbleText.text = "";
        BubbleImage.SetActive(false);
        ScrollObj.SetActive(false);
        CharacterImage.gameObject.SetActive(true);
        StartCoroutine(GetPlayer(data));
    }
    IEnumerator GetPlayer(CharacterData data)
    {
        float _time = 0;
        if (CharacterImage.color.a == 1)
        {
            SoundManager.Instance.PlaySfx(AudioClipName.Footsteps);
            while (_time <= CharacterDuration)
            {
                _time = _time + Time.deltaTime;
                CharacterImage.color = new Color(1, 1, 1, Mathf.Lerp(1, 0, _time / CharacterDuration));
                yield return null;
            }
            _time = 0;
        }
        CharacterImage.sprite = data.Sprite;
        ScrollText.text = data.PaperText;
        RequestedSpellText.text = data.RequestedSpellText;
        CharacterNameText.text = data.Name;
        SoundManager.Instance.PlaySfx(AudioClipName.Footsteps);
        while (_time <= CharacterDuration)
        {
            _time = _time + Time.deltaTime;
            CharacterImage.color = new Color(1, 1, 1, Mathf.Lerp(0, 1, _time / CharacterDuration));
            yield return null;
        }
        BubbleImage.SetActive(true);
        ScrollObj.SetActive(true);
        SetSpeechBubble(data.OpeningDialogue);
    }
    public void SetNewsScreen(bool on, int day = 0, string consequences = "")
    {
        if (on)
        {
            SoundManager.Instance.PlaySfx(AudioClipName.Paper);
            CharacterImage.gameObject.SetActive(false);
            BubbleImage.SetActive(false);
            ScrollObj.SetActive(false);
        }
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
        if (speechCoroutine != null)
            StopCoroutine(speechCoroutine);
        speechCoroutine = StartCoroutine(TypeSpeech(sentence));
    }
    IEnumerator TypeSpeech(string sentence)
    {
        yield return new WaitForSeconds(0.5f);
        foreach (var c in sentence)
        {
            BubbleText.text += c;
            yield return new WaitForSeconds(TextSpeed);
        }
        speechCoroutine = null;
    }

    //SCROLL
    public void OpenScroll()
    {
        SoundManager.Instance.PlaySfx(AudioClipName.Scroll);
        ScrollScreen.SetActive(true);
        ScrollButtons.SetActive(true);
        ScrollContent.SetActive(true);
    }
    public void CloseScroll()
    {
        if (ScrollScreen.activeInHierarchy)
            SoundManager.Instance.PlaySfx(AudioClipName.Scroll);

        ScrollScreen.SetActive(false);
        ScrollButtons.SetActive(true);
        ScrollContent.SetActive(true);
        ConfirmHandImage.sprite = ConfirmHandInitialSprite;
        CancelHandImage.sprite = CancelHandInitialSprite;
    }

    public void SetScrollObj(bool on)
    {
        ScrollObj.SetActive(on);
    }
    public void SetScrollButtons(bool on)
    {
        ScrollButtons.SetActive(on);
    }
    public void SetScrollContent(bool on)
    {
        ScrollContent.SetActive(on);
    }
}
