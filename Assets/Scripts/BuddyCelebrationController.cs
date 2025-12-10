using UnityEngine;

public class BuddyCelebrationController : MonoBehaviour
{
    public static BuddyCelebrationController Instance { get; private set; }

    [Header("Celebration Settings")]
    [Tooltip("Which animation to play when confetti appears")]
    public CelebrationType celebrationType = CelebrationType.Random;

    [Tooltip("Reference to Buddy's animator")]
    public CompanionAnimator buddyAnimator;

    [Header("Advanced Settings")]
    [Tooltip("Chance to celebrate (0-1). Set to 1 for always celebrate")]
    [Range(0f, 1f)]
    public float celebrationChance = 1f;

    [Tooltip("Delay before celebrating (seconds)")]
    public float celebrationDelay = 0f;

    public enum CelebrationType
    {
        Random,
        DanceOnly,
        ClapOnly,
        JumpOnly,
        Alternate
    }

    private int alternateIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (buddyAnimator == null)
        {
            buddyAnimator = FindObjectOfType<CompanionAnimator>();
        }
    }

    public void Celebrate()
    {
        if (buddyAnimator == null)
        {
            Debug.LogWarning("[BuddyCelebration] No CompanionAnimator found!");
            return;
        }

        if (Random.value > celebrationChance)
        {
            Debug.Log("[BuddyCelebration] Skipping celebration (chance roll)");
            return;
        }

        if (celebrationDelay > 0)
        {
            Invoke(nameof(PlayCelebration), celebrationDelay);
        }
        else
        {
            PlayCelebration();
        }
    }

    private void PlayCelebration()
    {
        switch (celebrationType)
        {
            case CelebrationType.Random:
                buddyAnimator.PlayExcitedReaction();
                break;

            case CelebrationType.DanceOnly:
                buddyAnimator.PlayDance();
                break;

            case CelebrationType.ClapOnly:
                buddyAnimator.PlayClap();
                break;

            case CelebrationType.JumpOnly:
                buddyAnimator.PlayJump();
                break;

            case CelebrationType.Alternate:
                switch (alternateIndex % 3)
                {
                    case 0:
                        buddyAnimator.PlayDance();
                        break;
                    case 1:
                        buddyAnimator.PlayClap();
                        break;
                    case 2:
                        buddyAnimator.PlayJump();
                        break;
                }
                alternateIndex++;
                break;
        }

        Debug.Log($"[BuddyCelebration] Buddy celebrating with {celebrationType}!");
    }

    public void CelebrateDance()
    {
        if (buddyAnimator != null)
        {
            buddyAnimator.PlayDance();
        }
    }

    public void CelebrateClap()
    {
        if (buddyAnimator != null)
        {
            buddyAnimator.PlayClap();
        }
    }

    public void CelebrateJump()
    {
        if (buddyAnimator != null)
        {
            buddyAnimator.PlayJump();
        }
    }
}
