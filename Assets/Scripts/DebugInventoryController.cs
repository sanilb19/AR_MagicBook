using UnityEngine;

public class DebugInventoryController : MonoBehaviour
{
    [Header("Debug Controls")]
    public KeyCode addCoinsKey = KeyCode.C;
    public KeyCode addTreatsKey = KeyCode.T;
    public KeyCode resetInventoryKey = KeyCode.R;
    public KeyCode showJournalKey = KeyCode.J;

    [Header("Debug Amounts")]
    public int debugCoinAmount = 50;
    public int debugTreatAmount = 5;

    private void Update()
    {
        if (Input.GetKeyDown(addCoinsKey))
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.AddCoins(debugCoinAmount);
                Debug.Log($"[Debug] Added {debugCoinAmount} coins");
            }
        }

        if (Input.GetKeyDown(addTreatsKey))
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.AddTreats(debugTreatAmount);
                Debug.Log($"[Debug] Added {debugTreatAmount} treats");
            }
        }

        if (Input.GetKeyDown(resetInventoryKey))
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.ResetInventory();
                Debug.Log("[Debug] Reset inventory to 0");
            }
        }

        if (Input.GetKeyDown(showJournalKey))
        {
            if (JournalUI.Instance != null)
            {
                JournalUI.Instance.ShowJournal();
                Debug.Log("[Debug] Showing journal");
            }
        }
    }

    private void OnGUI()
    {
        if (InventoryManager.Instance == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 150));
        GUILayout.Box("Debug Controls");
        GUILayout.Label($"C - Add {debugCoinAmount} Coins");
        GUILayout.Label($"T - Add {debugTreatAmount} Treats");
        GUILayout.Label($"R - Reset Inventory");
        GUILayout.Label($"J - Show Journal");
        GUILayout.Label($"");
        GUILayout.Label($"Current: {InventoryManager.Instance.coins} coins, {InventoryManager.Instance.treats} treats");
        GUILayout.EndArea();
    }
}
