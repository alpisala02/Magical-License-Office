using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Characters/Create New Characters")]
public class CharacterData: ScriptableObject
{
    public string Name;
    [TextArea]
    public string OpeningDialogue;
    public ConsequenceType Consequence;
    [TextArea]
    public string ConsequenceText;
    public Sprite Sprite;
    [TextArea]
    public string PaperText;

    [TextArea]
    public string RequestedSpellText;
}

public enum ConsequenceType
{
    GOOD,
    NOTHING,
    WANTER_POSTER_1,
    WANTER_POSTER_2,
    WANTER_POSTER_3,
    WANTER_POSTER_4,
    WANTER_POSTER_5
}
[Serializable]
public class Character
{
    public CharacterData Data;
}

