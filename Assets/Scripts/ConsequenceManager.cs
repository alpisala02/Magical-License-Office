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
    public List<GameObject> WantedPosters = new List<GameObject>();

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
                        WantedPosters[0].SetActive(true);
                        break;
                    case ConsequenceType.WANTER_POSTER_2:
                        WantedPosters[1].SetActive(true);
                    break;
                    case ConsequenceType.WANTER_POSTER_3:
                        WantedPosters[2].SetActive(true);
                    break;
                    case ConsequenceType.WANTER_POSTER_4:
                        WantedPosters[3].SetActive(true);
                    break;
                    case ConsequenceType.WANTER_POSTER_5:
                        WantedPosters[4].SetActive(true);
                    break;

                    default:
                        break;
            }
        }

    }
    public string GetConsequenceTexts()
    {
        string val = "";
        foreach (var item in ConsequenceTexts)
        {
            val += "* "+ item + "\n \n";
        }
        ConsequenceTexts.Clear();
        return string.IsNullOrWhiteSpace(val) ? "Bugün tüm haberler güzel!" : val;
    }

}