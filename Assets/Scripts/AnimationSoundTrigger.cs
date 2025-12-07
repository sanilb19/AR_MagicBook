using UnityEngine;

public class AnimationSoundTrigger : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Sound Clips")]
    public AudioClip waveSound;
    public AudioClip jumpSound;
    public AudioClip danceSound;
    public AudioClip clapSound;
    public AudioClip laughSound;
    public AudioClip footstepSound;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    public void PlayWaveSound()
    {
        PlaySound(waveSound);
    }

    public void PlayJumpSound()
    {
        PlaySound(jumpSound);
    }

    public void PlayDanceSound()
    {
        PlaySound(danceSound);
    }

    public void PlayClapSound()
    {
        PlaySound(clapSound);
    }

    public void PlayLaughSound()
    {
        PlaySound(laughSound);
    }

    public void PlayFootstepSound()
    {
        PlaySound(footstepSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
