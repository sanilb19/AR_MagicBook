using UnityEngine;

public class CompanionAnimator : MonoBehaviour
{
    [Header("References")]
    public Animator animator;

    [Header("Animation Names")]
    public string idleStateName = "Idle";
    public string waveStateName = "Waving";
    public string danceStateName = "Dancing";
    public string jumpStateName = "Jumping";
    public string clappingStateName = "Clapping";
    public string laughingStateName = "Sit_laughing";
    public string walkingStateName = "Walking";

    private const string TRIGGER_WAVE = "Wave";
    private const string TRIGGER_DANCE = "Dance";
    private const string TRIGGER_JUMP = "Jump";
    private const string TRIGGER_CLAP = "Clap";
    private const string TRIGGER_LAUGH = "Laugh";
    private const string TRIGGER_WALK = "Walk";
    private const string TRIGGER_IDLE = "Idle";

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    public void PlayWave()
    {
        if (animator != null)
        {
            animator.SetTrigger(TRIGGER_WAVE);
            Debug.Log("[CompanionAnimator] Playing Wave animation");
        }
    }

    public void PlayDance()
    {
        if (animator != null)
        {
            animator.SetTrigger(TRIGGER_DANCE);
            Debug.Log("[CompanionAnimator] Playing Dance animation");
        }
    }

    public void PlayJump()
    {
        if (animator != null)
        {
            animator.SetTrigger(TRIGGER_JUMP);
            Debug.Log("[CompanionAnimator] Playing Jump animation");
        }
    }

    public void PlayClap()
    {
        if (animator != null)
        {
            animator.SetTrigger(TRIGGER_CLAP);
            Debug.Log("[CompanionAnimator] Playing Clap animation");
        }
    }

    public void PlayLaugh()
    {
        if (animator != null)
        {
            animator.SetTrigger(TRIGGER_LAUGH);
            Debug.Log("[CompanionAnimator] Playing Laugh animation");
        }
    }

    public void PlayExcitedReaction()
    {
        int random = Random.Range(0, 3);
        switch (random)
        {
            case 0:
                PlayDance();
                break;
            case 1:
                PlayJump();
                break;
            case 2:
                PlayClap();
                break;
        }
    }

    public void PlayHappyReaction()
    {
        int random = Random.Range(0, 2);
        if (random == 0)
        {
            PlayJump();
        }
        else
        {
            PlayLaugh();
        }
    }

    public void PlayIdle()
    {
        if (animator != null)
        {
            animator.SetTrigger(TRIGGER_IDLE);
        }
    }
}
