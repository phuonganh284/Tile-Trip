using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip tapSfx;
    [SerializeField] private AudioClip popSfx;

    [Header("Music")]
    [SerializeField] private AudioClip bgm;

    private AudioSource audioSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
    }

    private void Start()
    {
        PlayMusic();
    }

    public void PlayTap()
    {
        audioSource.PlayOneShot(tapSfx);
    }

    public void PlayPop()
    {
        audioSource.PlayOneShot(popSfx);
    }

    public void PlayMusic()
    {
        if (bgm == null)
            return;
        musicSource.clip = bgm;
        musicSource.Play();
    }
}