using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public List<Character> CharacterList;

    [Header("Score")]
    public int RightDecisions;

    InputAction RestartAction;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        RestartAction = InputSystem.actions?.FindAction("ResetGame");
    }
    private void Update()
    {
        if (RestartAction != null && RestartAction.WasPressedThisFrame())
        {
            if (SoundManager.Instance != null)
                Destroy(SoundManager.Instance.gameObject);
            Destroy(gameObject);
            SceneManager.LoadScene("MainMenuScene");
        }
    }
    public List<Character> GetTodaysCharacters()
    {
        if (!CharacterList.Any())
        {
            SceneManager.LoadScene("EndScene");
            return new();
        }

        var goodCharacters = CharacterList.Where(x => x != null && x.Data != null && x.Data.Consequence == ConsequenceType.GOOD).ToList();
        var badCharacters = CharacterList.Where(x => x != null && x.Data != null && x.Data.Consequence != ConsequenceType.GOOD).ToList();
        if (goodCharacters.Count == 0 || badCharacters.Count < 2)
        {
            Debug.LogError("Cannot start a day: the remaining characters must include one good and two other characters.");
            SceneManager.LoadScene("EndScene");
            return new();
        }

        var _goodCharacter = goodCharacters.PickRandom();
        var _badCharacters = badCharacters.PickRandom(2).ToList();

        CharacterList.Remove(_goodCharacter);
        foreach (var character in _badCharacters)
        {
            CharacterList.Remove(character);
        }
        _badCharacters.Add(_goodCharacter);

        return _badCharacters.Shuffle().ToList();
    }
}
public static class EnumerableExtension
{
    public static T PickRandom<T>(this IEnumerable<T> source)
    {
        return source.PickRandom(1).Single();
    }
    public static IEnumerable<T> PickRandom<T>(this IEnumerable<T> source, int count)
    {
        return source.Shuffle().Take(count);
    }
    public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source)
    {
        return source.OrderBy(x => Guid.NewGuid());
    }
}