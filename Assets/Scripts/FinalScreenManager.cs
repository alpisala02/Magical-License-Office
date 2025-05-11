using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;

public class FinalScreenManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI FinalText;

    [TextArea]
    public string FinalOne;
    [TextArea]
    public string FinalTwo;
    [TextArea]
    public string FinalThird;
    void Start()
    {
        var score = GameManager.Instance.RightDecisions;
        scoreText.text = score.ToString();

        if (score < 6)
        {
            FinalText.text = FinalOne;
        }
        else if (score != 9)
        {
            FinalText.text = FinalTwo;
        }
        else
        {
            FinalText.text = FinalThird;
        }
    }
}
