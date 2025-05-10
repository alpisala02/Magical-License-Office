using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using static UnityEngine.Rendering.DebugUI;

public class PlayManager : MonoBehaviour
{
    public static PlayManager Instance;
    public PlayState CurrentPlayState;

    public int DayCount = 0;
    public List<Character> CharacterList;
    public Character CurrentCharacter;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(transform.parent);
        }
        Instance = this;
    }
    private void Start()
    {
        GoToNextState();
    }
    public void GoToNextState()
    {
        StartCoroutine(GoToNextGameStateRoutine());
    }
    public void DecisionMade(bool decision)
    {
        if ((decision && CurrentCharacter.Data.Consequence == ConsequenceType.GOOD) || (!decision && CurrentCharacter.Data.Consequence != ConsequenceType.GOOD))
            GameManager.Instance.RightDecisions++;

        if (decision && CurrentCharacter.Data.Consequence != ConsequenceType.GOOD)
        {
            ConsequenceManager.Instance.AddConsequence(CurrentCharacter.Data.Consequence, CurrentCharacter.Data.ConsequenceText);
        }

        UIManager.Instance.CloseScroll();
        GetNextCharacter();
    }
    private void GetNextCharacter()
    {
        if (CharacterList.Any())
        {
            CurrentCharacter = CharacterList.First();
            CharacterList.Remove(CurrentCharacter);
            UIManager.Instance.SetGameScreen(CurrentCharacter.Data);

        }else
            GoToNextState();
    }
    private float _time = 0;
    private float _duration = 0.8f;
    public IEnumerator GoToNextGameStateRoutine()
    {
        while (_time <= _duration)
        {
            _time = _time + Time.deltaTime;
            UIManager.Instance.SetBlackScreen(Mathf.Lerp(0, 255, _time / _duration));
            yield return null;
        }
        if (CurrentPlayState == PlayState.News)
        {
            UIManager.Instance.SetNewsScreen(false);
            CharacterList = GameManager.Instance.GetTodaysCharacters();
            if (!CharacterList.Any()) yield return null;
            CurrentCharacter = CharacterList.First();
            CharacterList.Remove(CurrentCharacter);
            UIManager.Instance.SetGameScreen(CurrentCharacter.Data);
            CurrentPlayState = PlayState.Game;
        }
        else if (CurrentPlayState == PlayState.Game)
        {
            DayCount++;
            ConsequenceManager.Instance.GetConsequenceVisuals();
            UIManager.Instance.SetNewsScreen(true, DayCount, ConsequenceManager.Instance.GetConsequenceTexts());
            CurrentPlayState = PlayState.News;
        }
        
        _time = 0;
        while (_time <= _duration)
        {
            _time = _time + Time.deltaTime;
            UIManager.Instance.SetBlackScreen(Mathf.Lerp(255, 0, _time / _duration));
            yield return null;
        }
    }
}
public enum PlayState
{
    Game,
    News
}