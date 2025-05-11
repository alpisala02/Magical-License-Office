using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    private void Start()
    {
        SoundManager.Instance.PlayMusic(AudioClipName.Shillings);
        musicSlider.value = 0.2f;
        sfxSlider.value = 0.8f;
    }
    public void Play()
    {
        SceneManager.LoadScene("SampleScene");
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
