using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[Serializable]
public class Character
{
    public CharacterData Data;
}


[CreateAssetMenu(fileName = "New Character", menuName = "Characters/Create New Characters")]
public class  CharacterData: ScriptableObject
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
}

public enum ConsequenceType
{
    GOOD,
    NOTHING,
    WANTER_POSTER_1
}