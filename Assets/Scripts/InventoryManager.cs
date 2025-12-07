using UnityEngine;
using UnityEngine.Events;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Inventory")]
    public int coins = 0;
    public int treats = 0;

    [Header("Events")]
    public UnityEvent<int> OnCoinsChanged;
    public UnityEvent<int> OnTreatsChanged;

    private const string COINS_KEY = "PlayerCoins";
    private const string TREATS_KEY = "PlayerTreats";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadInventory();
    }

    private void LoadInventory()
    {
        coins = PlayerPrefs.GetInt(COINS_KEY, 0);
        treats = PlayerPrefs.GetInt(TREATS_KEY, 0);

        OnCoinsChanged?.Invoke(coins);
        OnTreatsChanged?.Invoke(treats);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        PlayerPrefs.SetInt(COINS_KEY, coins);
        PlayerPrefs.Save();

        OnCoinsChanged?.Invoke(coins);
        Debug.Log($"[Inventory] Coins: {coins} (+{amount})");
    }

    public void AddTreats(int amount)
    {
        treats += amount;
        PlayerPrefs.SetInt(TREATS_KEY, treats);
        PlayerPrefs.Save();

        OnTreatsChanged?.Invoke(treats);
        Debug.Log($"[Inventory] Treats: {treats} (+{amount})");
    }

    public bool SpendTreats(int amount)
    {
        if (treats >= amount)
        {
            treats -= amount;
            PlayerPrefs.SetInt(TREATS_KEY, treats);
            PlayerPrefs.Save();

            OnTreatsChanged?.Invoke(treats);
            Debug.Log($"[Inventory] Spent {amount} treats. Remaining: {treats}");
            return true;
        }

        Debug.Log($"[Inventory] Not enough treats. Have: {treats}, Need: {amount}");
        return false;
    }

    public void ResetInventory()
    {
        coins = 0;
        treats = 0;
        PlayerPrefs.SetInt(COINS_KEY, 0);
        PlayerPrefs.SetInt(TREATS_KEY, 0);
        PlayerPrefs.Save();

        OnCoinsChanged?.Invoke(coins);
        OnTreatsChanged?.Invoke(treats);
    }
}
