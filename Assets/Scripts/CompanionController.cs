using System.Collections;
using UnityEngine;

public class CompanionController : MonoBehaviour
{
    public static CompanionController Instance { get; private set; }

    [Header("References")]
    public GameObject companionGameObject;
    public CompanionAnimator companionAnimator;
    public GameObject energyShotPrefab;

    [Header("Welcome Sequence")]
    public string welcomeMessage = "Welcome! Let's start our adventure!";
    public float welcomeDelay = 1f;
    public float energyShotDisplayTime = 2f;

    [Header("Audio Hooks")]
    public AudioSource audioSource;
    public AudioClip welcomeSound;
    public AudioClip energyShotSound;

    private bool hasCompletedWelcome = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (companionAnimator == null && companionGameObject != null)
        {
            companionAnimator = companionGameObject.GetComponent<CompanionAnimator>();
        }

        StartCoroutine(WelcomeSequence());
    }

    private IEnumerator WelcomeSequence()
    {
        Debug.Log("[CompanionController] Starting welcome sequence...");

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.Welcome);
        }

        yield return new WaitForSeconds(welcomeDelay);

        if (companionAnimator != null)
        {
            companionAnimator.PlayWave();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayWelcome();
        }
        else if (audioSource != null && welcomeSound != null)
        {
            audioSource.PlayOneShot(welcomeSound);
        }

        yield return new WaitForSeconds(1f);

        if (AIMessageUI.Instance != null)
        {
            AIMessageUI.Instance.ShowMessage(null, welcomeMessage, null);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.ShowingEnergyShot);
        }

        yield return StartCoroutine(ShowEnergyShot());

        yield return new WaitForSeconds(1f);

        hasCompletedWelcome = true;

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.WaitingForInput);
        }

        if (JournalUI.Instance != null)
        {
            JournalUI.Instance.ShowJournal();
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayJournalOpen();
            }
        }

        Debug.Log("[CompanionController] Welcome sequence complete!");
    }

    private IEnumerator ShowEnergyShot()
    {
        Debug.Log("[CompanionController] Showing Energy Shot!");

        if (energyShotPrefab != null && companionGameObject != null)
        {
            Vector3 spawnPos = companionGameObject.transform.position + Vector3.up * 1.5f;
            GameObject energyShot = Instantiate(energyShotPrefab, spawnPos, Quaternion.identity);

            if (audioSource != null && energyShotSound != null)
            {
                audioSource.PlayOneShot(energyShotSound);
            }

            yield return new WaitForSeconds(energyShotDisplayTime);

            Destroy(energyShot);
        }
        else
        {
            Debug.LogWarning("[CompanionController] Energy Shot prefab not assigned!");
            yield return new WaitForSeconds(energyShotDisplayTime);
        }
    }

    public void OnContinueSelected()
    {
        Debug.Log("[CompanionController] Continue selected - showing journal again");
        StartCoroutine(ContinueSequence());
    }

    public void OnGiveTreatSelected()
    {
        Debug.Log("[CompanionController] Give Treat selected");
        StartCoroutine(GiveTreatSequence());
    }

    public void OnDoTaskSelected()
    {
        Debug.Log("[CompanionController] Do Task selected");
        StartCoroutine(DoTaskSequence());
    }

    public void OnLearnSelected()
    {
        Debug.Log("[CompanionController] Learn selected");
        StartCoroutine(LearnSequence());
    }

    public void OnAnswerSelected()
    {
        Debug.Log("[CompanionController] Answer/Share selected");
        StartCoroutine(AnswerSequence());
    }

    private IEnumerator ContinueSequence()
    {
        yield return new WaitForSeconds(0.5f);

        if (JournalUI.Instance != null)
        {
            JournalUI.Instance.ShowJournal();
        }
    }

    private IEnumerator GiveTreatSequence()
    {
        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.GivingTreat);
        }

        if (companionAnimator != null)
        {
            companionAnimator.PlayHappyReaction();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayHappy();
        }

        if (AIMessageUI.Instance != null)
        {
            AIMessageUI.Instance.ShowMessage(null, "Yay! Thank you for the treat!", null);
        }

        yield return new WaitForSeconds(1.5f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.Celebrating);
        }

        if (RewardSystem.Instance != null && companionGameObject != null)
        {
            RewardSystem.Instance.SpawnTreatReward(companionGameObject.transform.position);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.WaitingForInput);
        }
    }

    private IEnumerator DoTaskSequence()
    {
        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.ExecutingTask);
        }

        if (companionAnimator != null)
        {
            companionAnimator.PlayExcitedReaction();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayExcited();
        }

        if (AIMessageUI.Instance != null)
        {
            AIMessageUI.Instance.ShowMessage(null, "Great job on completing the task!", null);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.Celebrating);
        }

        if (RewardSystem.Instance != null && companionGameObject != null)
        {
            RewardSystem.Instance.SpawnTaskReward(companionGameObject.transform.position);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.WaitingForInput);
        }
    }

    private IEnumerator LearnSequence()
    {
        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.Learning);
        }

        if (companionAnimator != null)
        {
            companionAnimator.PlayClap();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayExcited();
        }

        if (AIMessageUI.Instance != null)
        {
            AIMessageUI.Instance.ShowMessage(null, "Amazing! You learned something new!", null);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.Celebrating);
        }

        if (RewardSystem.Instance != null && companionGameObject != null)
        {
            RewardSystem.Instance.SpawnTaskReward(companionGameObject.transform.position);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.WaitingForInput);
        }
    }

    private IEnumerator AnswerSequence()
    {
        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.Answering);
        }

        if (companionAnimator != null)
        {
            companionAnimator.PlayClap();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayExcited();
        }

        if (AIMessageUI.Instance != null)
        {
            AIMessageUI.Instance.ShowMessage(null, "Wonderful answer! Keep sharing!", null);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.Celebrating);
        }

        if (RewardSystem.Instance != null && companionGameObject != null)
        {
            RewardSystem.Instance.SpawnTaskReward(companionGameObject.transform.position);
        }

        yield return new WaitForSeconds(2f);

        if (CompanionStateManager.Instance != null)
        {
            CompanionStateManager.Instance.SetState(CompanionState.WaitingForInput);
        }
    }
}
