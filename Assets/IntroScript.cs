using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroScript : MonoBehaviour
{
    public void GoToNextScene()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
