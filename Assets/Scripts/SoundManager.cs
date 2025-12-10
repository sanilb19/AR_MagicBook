using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource uiAudioSource;

    [Header("UI Sounds")]
    public AudioClip journalOpenSound;
    public AudioClip journalCloseSound;
    public AudioClip buttonClickSound;
    public AudioClip buttonHoverSound;
    public AudioClip rewardSound;
    public AudioClip coinSound;
    public AudioClip treatSound;

    [Header("Companion Sounds")]
    public AudioClip welcomeSound;
    public AudioClip happySound;
    public AudioClip excitedSound;
    public AudioClip celebrationSound;

    [Header("Voice")]
    public AudioClip energyShotSound;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float uiVolume = 0.7f;
    [Range(0f, 1f)]
    public float companionVolume = 0.8f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (uiAudioSource == null)
        {
            uiAudioSource = gameObject.AddComponent<AudioSource>();
            uiAudioSource.playOnAwake = false;
        }

        LoadSounds();
    }

    private void LoadSounds()
    {
        journalOpenSound = LoadSound("SFX_FastUiClick01");
        journalCloseSound = LoadSound("SFX_FastUiClick02");
        buttonClickSound = LoadSound("SFX_FastUiClickTonal01");
        buttonHoverSound = LoadSound("SFX_FastUiChangeOption01");
        rewardSound = LoadSound("SFX_FastUiSoundMusical01");
        coinSound = LoadSound("SFX_FastUiCheckBox01");
        treatSound = LoadSound("SFX_FastUiCheckBox05");
        celebrationSound = LoadSound("SFX_FastUiSoundMusical04");
        happySound = LoadSound("SFX_FastUiClickTonal05");
        excitedSound = LoadSound("SFX_FastUiClickTonal09");
        energyShotSound = LoadSound("SFX_FastUiSoundMusical02");

        Debug.Log("[SoundManager] Sounds loaded successfully");
    }

    private AudioClip LoadSound(string soundName)
    {
        AudioClip clip = Resources.Load<AudioClip>($"FastUISounds/{soundName}");
        if (clip == null)
        {
            clip = Resources.Load<AudioClip>(soundName);
        }
        
        if (clip == null)
        {
            Debug.LogWarning($"[SoundManager] Could not load sound: {soundName}");
        }
        
        return clip;
    }

    public void PlayUISound(AudioClip clip)
    {
        if (clip != null && uiAudioSource != null)
        {
            uiAudioSource.PlayOneShot(clip, uiVolume);
        }
    }

    public void PlayCompanionSound(AudioClip clip)
    {
        if (clip != null && uiAudioSource != null)
        {
            uiAudioSource.PlayOneShot(clip, companionVolume);
        }
    }

    public void PlayJournalOpen()
    {
        PlayUISound(journalOpenSound);
    }

    public void PlayJournalClose()
    {
        PlayUISound(journalCloseSound);
    }

    public void PlayButtonClick()
    {
        PlayUISound(buttonClickSound);
    }

    public void PlayButtonHover()
    {
        PlayUISound(buttonHoverSound);
    }

    public void PlayReward()
    {
        PlayUISound(rewardSound);
    }

    public void PlayCoin()
    {
        PlayUISound(coinSound);
    }

    public void PlayTreat()
    {
        PlayUISound(treatSound);
    }

    public void PlayWelcome()
    {
        PlayCompanionSound(welcomeSound);
    }

    public void PlayHappy()
    {
        PlayCompanionSound(happySound);
    }

    public void PlayExcited()
    {
        PlayCompanionSound(excitedSound);
    }

    public void PlayCelebration()
    {
        PlayCompanionSound(celebrationSound);
    }

    public void PlayEnergyShot()
    {
        PlayUISound(energyShotSound);
    }
}
