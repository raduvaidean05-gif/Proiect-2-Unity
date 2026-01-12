using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sound Effects")]
    public AudioClip jumpSound;
    public AudioClip powerUpSound;
    public AudioClip deathSound;
    public AudioClip clickSound;

    private AudioSource source;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D
    }

    public void PlayJump() { if (jumpSound != null) source.PlayOneShot(jumpSound); }
    public void PlayPowerUp() { if (powerUpSound != null) source.PlayOneShot(powerUpSound); }
    public void PlayDeath() { if (deathSound != null) source.PlayOneShot(deathSound); }
    public void PlayClick() { if (clickSound != null) source.PlayOneShot(clickSound); }
}


