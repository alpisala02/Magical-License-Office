using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ConsequenceManager : Singleton<ConsequenceManager>
{
    public List<ConsequenceType> Consequences = new List<ConsequenceType>();
    public List<string> ConsequenceTexts = new List<string>();

    public void AddConsequence(ConsequenceType consequence,string consequenceText)
    {
        Consequences.Add(consequence);
        ConsequenceTexts.Add(consequenceText);
    }
    public void GetConsequenceVisuals()
    {
        foreach (var consequence in Consequences)
        {
            switch (consequence)
            {
                    case ConsequenceType.GOOD:
                        break;
                    case ConsequenceType.NOTHING:
                        break;
                    case ConsequenceType.WANTER_POSTER_1:
                        break;
                    case ConsequenceType.WANTER_POSTER_2:
                        break;
                    case ConsequenceType.WANTER_POSTER_3:
                        break;
                    case ConsequenceType.WANTER_POSTER_4:
                        break;
                    case ConsequenceType.WANTER_POSTER_5:
                        break;
                    default:
                        break;
            }
        }
    }
    public string GetConsequenceTexts()
    {
        string val = "";
        foreach (var item in Consequences)
        {
            val += item + "\n";
        }
        Consequences.Clear();
        return string.IsNullOrWhiteSpace(val) ? "No news today!" : val;
    }

}