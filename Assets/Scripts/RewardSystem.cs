using System.Collections;
using UnityEngine;

public class RewardSystem : MonoBehaviour
{
    public static RewardSystem Instance { get; private set; }

    [Header("Reward Prefabs")]
    public GameObject coinPrefab;
    public GameObject confettiPrefab;

    [Header("Spawn Settings")]
    public float spawnHeight = 1.5f;
    public float spawnRadius = 0.5f;
    public float effectDuration = 3f;

    [Header("Reward Amounts")]
    public int coinRewardAmount = 10;
    public int treatRewardAmount = 1;

    [Header("Audio Hooks")]
    public AudioSource rewardAudioSource;
    public AudioClip coinSound;
    public AudioClip confettiSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SpawnTaskReward(Vector3 position)
    {
        StartCoroutine(SpawnRewardSequence(position, true));
    }

    public void SpawnTreatReward(Vector3 position)
    {
        StartCoroutine(SpawnRewardSequence(position, false));
    }

    private IEnumerator SpawnRewardSequence(Vector3 basePosition, bool isTaskReward)
    {
        Vector3 spawnPos = basePosition + Vector3.up * spawnHeight;

        if (confettiPrefab != null)
        {
            GameObject confetti = Instantiate(confettiPrefab, spawnPos, Quaternion.identity);
            Destroy(confetti, effectDuration);

            if (rewardAudioSource != null && confettiSound != null)
            {
                rewardAudioSource.PlayOneShot(confettiSound);
            }

            TriggerBuddyCelebration();
        }

        yield return new WaitForSeconds(0.3f);

        if (coinPrefab != null)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
                Vector3 offset = new Vector3(randomCircle.x, 0, randomCircle.y);
                Vector3 coinPos = spawnPos + offset;

                GameObject coin = Instantiate(coinPrefab, coinPos, Quaternion.identity);
                Destroy(coin, effectDuration);

                yield return new WaitForSeconds(0.15f);
            }

            if (rewardAudioSource != null && coinSound != null)
            {
                rewardAudioSource.PlayOneShot(coinSound);
            }
        }

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddCoins(coinRewardAmount);
            InventoryManager.Instance.AddTreats(treatRewardAmount);

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayReward();
            }
        }

        Debug.Log($"[RewardSystem] Spawned {(isTaskReward ? "task" : "treat")} reward!");
    }

    public void SpawnCelebration(Vector3 position)
    {
        if (confettiPrefab != null)
        {
            Vector3 spawnPos = position + Vector3.up * spawnHeight;
            GameObject confetti = Instantiate(confettiPrefab, spawnPos, Quaternion.identity);
            Destroy(confetti, effectDuration);

            if (confettiSound != null && rewardAudioSource != null)
            {
                rewardAudioSource.PlayOneShot(confettiSound);
            }
            else if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayCelebration();
            }

            TriggerBuddyCelebration();
        }
    }

    private void TriggerBuddyCelebration()
    {
        if (BuddyCelebrationController.Instance != null)
        {
            BuddyCelebrationController.Instance.Celebrate();
        }
        else
        {
            CompanionAnimator buddyAnimator = FindObjectOfType<CompanionAnimator>();
            if (buddyAnimator != null)
            {
                buddyAnimator.PlayExcitedReaction();
                Debug.Log("[RewardSystem] Buddy is celebrating with confetti!");
            }
        }
    }
}
