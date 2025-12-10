using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

public class GameManagerSetupHelper : EditorWindow
{
    [MenuItem("Tools/Companion Adventure/Create GameManager")]
    public static void CreateGameManager()
    {
        GameObject existingGM = GameObject.Find("GameManager");
        if (existingGM != null)
        {
            bool replace = EditorUtility.DisplayDialog(
                "GameManager Exists",
                "A GameManager already exists. Replace it?",
                "Replace", "Cancel"
            );

            if (replace)
            {
                DestroyImmediate(existingGM);
            }
            else
            {
                Selection.activeGameObject = existingGM;
                return;
            }
        }

        GameObject gm = new GameObject("GameManager");
        gm.transform.position = Vector3.zero;

        CompanionController controller = gm.AddComponent<CompanionController>();
        InventoryManager inventory = gm.AddComponent<InventoryManager>();
        RewardSystem rewards = gm.AddComponent<RewardSystem>();
        CompanionStateManager stateManager = gm.AddComponent<CompanionStateManager>();
        SoundManager soundManager = gm.AddComponent<SoundManager>();
        VoiceBackendConnection voiceBackend = gm.AddComponent<VoiceBackendConnection>();
        HandGestureController handGesture = gm.AddComponent<HandGestureController>();
        JournalGestureOpener journalOpener = gm.AddComponent<JournalGestureOpener>();
        
        AudioSource audioSource = gm.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        gm.AddComponent<DebugInventoryController>();
        gm.AddComponent<SceneSetupValidator>();

        GameObject buddy = GameObject.Find("Buddy");
        if (buddy == null)
        {
            Transform buddyTransform = FindDeepChild(null, "Buddy");
            if (buddyTransform != null)
            {
                buddy = buddyTransform.gameObject;
            }
        }

        if (buddy != null)
        {
            controller.companionGameObject = buddy;

            CompanionAnimator companionAnim = buddy.GetComponent<CompanionAnimator>();
            if (companionAnim == null)
            {
                companionAnim = buddy.AddComponent<CompanionAnimator>();
                Debug.Log("✅ Added CompanionAnimator to Buddy");
            }
            controller.companionAnimator = companionAnim;

            Debug.Log("✅ Buddy assigned to CompanionController");
        }
        else
        {
            Debug.LogWarning("⚠️ Could not find Buddy GameObject. Assign manually in CompanionController.");
        }

        controller.audioSource = audioSource;
        rewards.rewardAudioSource = audioSource;
        soundManager.uiAudioSource = audioSource;

        string energyShotPath = "Assets/Prefabs/EnergyShot.prefab";
        GameObject energyShot = AssetDatabase.LoadAssetAtPath<GameObject>(energyShotPath);
        if (energyShot != null)
        {
            controller.energyShotPrefab = energyShot;
            Debug.Log("✅ Energy Shot prefab assigned");
        }
        else
        {
            Debug.LogWarning("⚠️ Energy Shot prefab not found. Create it first or assign manually.");
        }

        string coinPath = "Assets/EpicVictoryEffects/Prefabs/BG_Effects/Coin_01.prefab";
        GameObject coin = AssetDatabase.LoadAssetAtPath<GameObject>(coinPath);
        if (coin != null)
        {
            rewards.coinPrefab = coin;
            Debug.Log("✅ Coin prefab assigned");
        }

        string confettiPath = "Assets/EpicVictoryEffects/Prefabs/BG_Effects/Confetti_01.prefab";
        GameObject confetti = AssetDatabase.LoadAssetAtPath<GameObject>(confettiPath);
        if (confetti != null)
        {
            rewards.confettiPrefab = confetti;
            Debug.Log("✅ Confetti prefab assigned");
        }

        Selection.activeGameObject = gm;

        Debug.Log("✅ GameManager created! Check Inspector for any missing references.");
        Debug.Log("💡 Use SceneSetupValidator to verify setup (right-click component).");
    }

    private static Transform FindDeepChild(Transform parent, string name)
    {
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.name == name)
            {
                return obj.transform;
            }
        }
        return null;
    }

    [MenuItem("Tools/Companion Adventure/Complete Auto-Setup")]
    public static void CompleteSetup()
    {
        bool proceed = EditorUtility.DisplayDialog(
            "Auto-Setup Companion Adventure",
            "This will create:\n• GameManager with all components\n• Journal UI Canvas\n\nNote: You still need to create the Energy Shot prefab manually.\n\nContinue?",
            "Yes", "Cancel"
        );

        if (!proceed) return;

        CreateGameManager();
        JournalUISetupHelper.CreateJournalUI();

        Debug.Log("========================================");
        Debug.Log("🎉 AUTO-SETUP COMPLETE!");
        Debug.Log("========================================");
        Debug.Log("✅ GameManager created");
        Debug.Log("✅ Journal UI created");
        Debug.Log("");
        Debug.Log("📋 NEXT STEPS:");
        Debug.Log("1. Create Energy Shot prefab (see SETUP_CHECKLIST.md)");
        Debug.Log("2. Configure Buddy Animator Controller");
        Debug.Log("3. Assign Energy Shot prefab to CompanionController");
        Debug.Log("4. Run SceneSetupValidator (right-click component)");
        Debug.Log("5. Enter Play Mode and test!");
        Debug.Log("========================================");
    }
}
#endif
