using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{

    [SerializeField] private AudioClip[] _audioClips;
    public AudioSource MusicSource, SfxSource;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        MusicSource.volume = 0.5f;
        SfxSource.volume = 0.4f;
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
    Nothing=99,
    Footsteps=0,
    Paper
}
