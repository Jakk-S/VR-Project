using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioSource sfxSource;

    private AudioClip[] battle, menu, hit;
    
    public AudioClip[] Shots { get; private set; }

    private void Initialize()
    {
        battle = Resources.LoadAll<AudioClip>("BGM/Battle");
        menu = Resources.LoadAll<AudioClip>("BGM/Menu");
        Shots = Resources.LoadAll<AudioClip>("SFX/Shot");
        hit = Resources.LoadAll<AudioClip>("SFX/Hit");
    }

    public void PlayBattle()
    {
        bgmSource.clip = battle[Random.Range(0, battle.Length)];
        bgmSource.Play();
    }

    public void PlayMenu()
    {
        bgmSource.clip = menu[Random.Range(0, menu.Length)];
        bgmSource.Play();
    }

    public void PlayHit()
    {
        sfxSource.PlayOneShot(hit[Random.Range(0, hit.Length)]);
    }
}
