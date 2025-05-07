using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    private void Start()
    {
        musicSlider.value = SoundManager.Instance.MusicSource.volume;
        sfxSlider.value = SoundManager.Instance.SfxSource.volume;
    }
    public void Play()
    {
        SceneManager.LoadScene("SampleScene");
        GameManager.Instance.ChangeGameState();
    }
    public void QuitGame()
    {
        Application.Quit();
    }


    public void SetAudioVolumes()
    {
        SoundManager.Instance.MusicSource.volume = musicSlider.value;
        SoundManager.Instance.SfxSource.volume = sfxSlider.value;
    }
}
