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
        RestartAction = InputSystem.actions.FindAction("ResetGame");
    }
    private void Update()
    {
        if (RestartAction.WasPressedThisFrame())
        {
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

        var _goodCharacter = CharacterList.Where(x => x.Data.Consequence == ConsequenceType.GOOD).PickRandom();
        var _badCharacters = CharacterList.Where(x => x.Data.Consequence != ConsequenceType.GOOD).PickRandom(2).ToList();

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