using TMPro;
using UnityEngine;

public class FinalScreenManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    void Start()
    {
        scoreText.text = GameManager.Instance.RightDecisions.ToString();
    }
}
