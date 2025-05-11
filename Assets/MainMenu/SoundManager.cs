using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{

    [SerializeField] private AudioClip[] _audioClips;
    public AudioSource MusicSource, SfxSource;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        MusicSource.volume = 0.1f;
        SfxSource.volume = 0.9f;
    }
    public void PlayMusic(AudioClipName clip)
    {
        MusicSource.clip = _audioClips[(int)clip];
        MusicSource.Play();
    }
    public void PlaySfx(AudioClipName clip)
    {
        if (clip == AudioClipName.Nothing) return;
        SfxSource.PlayOneShot(_audioClips[(int)clip]);
    }

}
public enum AudioClipName
{
    Footsteps=0,
    Paper,
    Fire_In,
    Fire_Out,
    Shillings,
    Cat,
    Nothing = 99,
}
