using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public List<Character> CharacterList;
    public static GameManager Instance;

    [Header("Score")]
    public int RightDecisions;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(transform.parent);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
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
        var _badCharacters = CharacterList.Where(x => x.Data.Consequence != ConsequenceType.GOOD).PickRandom(2);
        
        CharacterList.Remove(_goodCharacter);
        foreach (var character in _badCharacters)
        {
            CharacterList.Remove(character);
        }

        return _badCharacters.Append(_goodCharacter).ToList();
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