using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ConsequenceManager : MonoBehaviour
{
    public static ConsequenceManager Instance;
    public List<ConsequenceType> Consequences = new List<ConsequenceType>();
    public List<string> ConsequenceTexts = new List<string>();
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(transform.parent);
        }
        Instance = this;
    }
    public void AddConsequence(ConsequenceType consequence,string consequenceText)
    {
        Consequences.Add(consequence);
        ConsequenceTexts.Add(consequenceText);
    }
    public void GetConsequenceVisuals()
    {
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