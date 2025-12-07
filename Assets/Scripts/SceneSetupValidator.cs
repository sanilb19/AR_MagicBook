using UnityEngine;

public class SceneSetupValidator : MonoBehaviour
{
    [Header("Scene Setup Validation")]
    public bool validateOnStart = true;

    private void Start()
    {
        if (validateOnStart)
        {
            ValidateSetup();
        }
    }

    [ContextMenu("Validate Scene Setup")]
    public void ValidateSetup()
    {
        Debug.Log("=== Scene Setup Validation ===");

        bool allValid = true;

        allValid &= CheckSingleton<InventoryManager>("InventoryManager");
        allValid &= CheckSingleton<RewardSystem>("RewardSystem");
        allValid &= CheckSingleton<CompanionController>("CompanionController");
        allValid &= CheckSingleton<JournalUI>("JournalUI");
        allValid &= CheckSingleton<AIMessageUI>("AIMessageUI");

        CheckComponent<CompanionAnimator>("CompanionAnimator (should be on Buddy)");

        if (allValid)
        {
            Debug.Log("✅ All core systems found!");
        }
        else
        {
            Debug.LogWarning("⚠️ Some systems are missing. Check console for details.");
        }

        ValidateReferences();

        Debug.Log("=== Validation Complete ===");
    }

    private bool CheckSingleton<T>(string name) where T : MonoBehaviour
    {
        T instance = FindObjectOfType<T>();
        if (instance != null)
        {
            Debug.Log($"✅ {name} found");
            return true;
        }
        else
        {
            Debug.LogError($"❌ {name} NOT FOUND - Add this component to scene");
            return false;
        }
    }

    private void CheckComponent<T>(string name) where T : MonoBehaviour
    {
        T component = FindObjectOfType<T>();
        if (component != null)
        {
            Debug.Log($"✅ {name} found");
        }
        else
        {
            Debug.LogWarning($"⚠️ {name} not found - might need to be added");
        }
    }

    private void ValidateReferences()
    {
        Debug.Log("\n=== Reference Validation ===");

        if (CompanionController.Instance != null)
        {
            var controller = CompanionController.Instance;

            if (controller.companionGameObject == null)
                Debug.LogError("❌ CompanionController: companionGameObject not assigned");
            else
                Debug.Log("✅ CompanionController: companionGameObject assigned");

            if (controller.energyShotPrefab == null)
                Debug.LogWarning("⚠️ CompanionController: energyShotPrefab not assigned");
            else
                Debug.Log("✅ CompanionController: energyShotPrefab assigned");
        }

        if (RewardSystem.Instance != null)
        {
            var rewards = RewardSystem.Instance;

            if (rewards.coinPrefab == null)
                Debug.LogWarning("⚠️ RewardSystem: coinPrefab not assigned");
            else
                Debug.Log("✅ RewardSystem: coinPrefab assigned");

            if (rewards.confettiPrefab == null)
                Debug.LogWarning("⚠️ RewardSystem: confettiPrefab not assigned");
            else
                Debug.Log("✅ RewardSystem: confettiPrefab assigned");
        }

        if (JournalUI.Instance != null)
        {
            var journal = JournalUI.Instance;

            if (journal.journalPanel == null)
                Debug.LogError("❌ JournalUI: journalPanel not assigned");
            else
                Debug.Log("✅ JournalUI: journalPanel assigned");

            if (journal.coinText == null)
                Debug.LogWarning("⚠️ JournalUI: coinText not assigned");
            else
                Debug.Log("✅ JournalUI: coinText assigned");
        }
    }
}
