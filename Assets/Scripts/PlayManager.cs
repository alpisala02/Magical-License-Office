using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using static UnityEngine.Rendering.DebugUI;

public class PlayManager : Singleton<PlayManager>
{
    public PlayState CurrentPlayState;

    public int DayCount = 0;
    public List<Character> CharacterList;
    public Character CurrentCharacter;

    public PropAnimation ApproveAnimator;
    public PropAnimation CancelAnimator;
    void Awake()
    {
        ApproveAnimator.OnAnimationIsOver.AddListener(() => GetNextCharacter());
        CancelAnimator.OnAnimationIsOver.AddListener(() => GetNextCharacter());
    }
    private void Start()
    {
        GoToNextState();
    }
    public void GoToNextState()
    {
        StartCoroutine(GoToNextGameStateRoutine());
    }
    bool isMakingDecision = false;
    public void DecisionMade(bool decision)
    {
        if (isMakingDecision) return;
        isMakingDecision = true;

        if ((decision && CurrentCharacter.Data.Consequence == ConsequenceType.GOOD) ||
            (!decision && CurrentCharacter.Data.Consequence != ConsequenceType.GOOD))
            GameManager.Instance.RightDecisions++;

        UIManager.Instance.SetScrollButtons(false); 
        UIManager.Instance.SetScrollObj(false);
        if (decision)
        {
            ConsequenceManager.Instance.AddConsequence(CurrentCharacter.Data.Consequence, CurrentCharacter.Data.ConsequenceText);
            ApproveAnimator.TriggerAnimator();
        }
        else
        {
            UIManager.Instance.SetScrollContent(false);
            CancelAnimator.TriggerAnimator();
        }
        isMakingDecision = false;
    }
    private void GetNextCharacter()
    {
        UIManager.Instance.CloseScroll();
        if (CharacterList.Any())
        {
            CurrentCharacter = CharacterList.First();
            CharacterList.Remove(CurrentCharacter);
            UIManager.Instance.SetGameScreen(CurrentCharacter.Data);
        }
        else
            GoToNextState();
    }
    private float _time = 0;
    private float _duration = 0.8f;
    public IEnumerator GoToNextGameStateRoutine()
    {
        if (CurrentPlayState == PlayState.News)
        {
            UIManager.Instance.SetNewsScreen(false);
            CharacterList = GameManager.Instance.GetTodaysCharacters();
            if (!CharacterList.Any()) yield return null;
            GetNextCharacter();
            CurrentPlayState = PlayState.Game;
        }
        else if (CurrentPlayState == PlayState.Game)
        {
            while (_time <= _duration)
            {
                _time = _time + Time.deltaTime;
                UIManager.Instance.SetBlackScreen(Mathf.Lerp(0, 1, _time / _duration));
                yield return null;
            }

            DayCount++;
            ConsequenceManager.Instance.GetConsequenceVisuals();
            UIManager.Instance.SetNewsScreen(true, DayCount, ConsequenceManager.Instance.GetConsequenceTexts());
            CurrentPlayState = PlayState.News;
            SoundManager.Instance.PlaySfx(AudioClipName.Morning);
            _time = 0;
            while (_time <= _duration)
            {
                _time = _time + Time.deltaTime;
                UIManager.Instance.SetBlackScreen(Mathf.Lerp(1, 0, _time / _duration));
                yield return null;
            }
        }
        
    }
}
public enum PlayState
{
    Game,
    News
}