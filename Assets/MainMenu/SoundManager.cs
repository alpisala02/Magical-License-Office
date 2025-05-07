using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioClip[] _audioClips;
    public AudioSource MusicSource, SfxSource;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(transform.parent);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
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
        SfxSource.PlayOneShot(_audioClips[(int)clip]);
    }

}
public enum AudioClipName
{

}
