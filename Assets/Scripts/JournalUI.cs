using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JournalUI : MonoBehaviour
{
    public static JournalUI Instance { get; private set; }

    [Header("UI References")]
    public GameObject journalPanel;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI treatText;

    [Header("Buttons")]
    public Button continueButton;
    public Button giveTreatButton;
    public Button doTaskButton;
    public Button learnButton;
    public Button answerButton;

    [Header("Settings")]
    public int treatCost = 1;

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
        SetupButtons();
        UpdateInventoryDisplay();

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnCoinsChanged.AddListener(OnCoinsUpdated);
            InventoryManager.Instance.OnTreatsChanged.AddListener(OnTreatsUpdated);
        }

        HideJournal();
    }

    private void SetupButtons()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueClicked);
        }

        if (giveTreatButton != null)
        {
            giveTreatButton.onClick.AddListener(OnGiveTreatClicked);
        }

        if (doTaskButton != null)
        {
            doTaskButton.onClick.AddListener(OnDoTaskClicked);
        }

        if (learnButton != null)
        {
            learnButton.onClick.AddListener(OnLearnClicked);
        }

        if (answerButton != null)
        {
            answerButton.onClick.AddListener(OnAnswerClicked);
        }
    }

    public void ShowJournal()
    {
        if (journalPanel != null)
        {
            journalPanel.SetActive(true);
            UpdateInventoryDisplay();
            UpdateButtonStates();

            VRJournalPositioner positioner = GetComponent<VRJournalPositioner>();
            if (positioner != null)
            {
                positioner.PositionInFrontOfCamera();
            }

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayJournalOpen();
            }

            Debug.Log("[JournalUI] Journal opened");
        }
    }

    public void HideJournal()
    {
        if (journalPanel != null)
        {
            journalPanel.SetActive(false);

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayJournalClose();
            }

            Debug.Log("[JournalUI] Journal closed");
        }
    }

    private void UpdateInventoryDisplay()
    {
        if (InventoryManager.Instance != null)
        {
            if (coinText != null)
            {
                coinText.text = $"Coins: {InventoryManager.Instance.coins}";
            }

            if (treatText != null)
            {
                treatText.text = $"Treats: {InventoryManager.Instance.treats}";
            }
        }
    }

    private void UpdateButtonStates()
    {
        if (giveTreatButton != null && InventoryManager.Instance != null)
        {
            giveTreatButton.interactable = InventoryManager.Instance.treats >= treatCost;
        }
    }

    private void OnCoinsUpdated(int newAmount)
    {
        if (coinText != null)
        {
            coinText.text = $"Coins: {newAmount}";
        }
    }

    private void OnTreatsUpdated(int newAmount)
    {
        if (treatText != null)
        {
            treatText.text = $"Treats: {newAmount}";
        }
        UpdateButtonStates();
    }

    private void OnContinueClicked()
    {
        Debug.Log("[JournalUI] Continue clicked");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonClick();
        }

        HideJournal();

        if (CompanionController.Instance != null)
        {
            CompanionController.Instance.OnContinueSelected();
        }
    }

    private void OnGiveTreatClicked()
    {
        Debug.Log("[JournalUI] Give Treat clicked");

        if (InventoryManager.Instance != null && InventoryManager.Instance.SpendTreats(treatCost))
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayButtonClick();
            }

            HideJournal();

            if (CompanionController.Instance != null)
            {
                CompanionController.Instance.OnGiveTreatSelected();
            }
        }
    }

    private void OnDoTaskClicked()
    {
        Debug.Log("[JournalUI] Do Task clicked");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonClick();
        }

        HideJournal();

        if (CompanionController.Instance != null)
        {
            CompanionController.Instance.OnDoTaskSelected();
        }
    }

    private void OnLearnClicked()
    {
        Debug.Log("[JournalUI] Learn clicked");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonClick();
        }

        HideJournal();

        if (CompanionController.Instance != null)
        {
            CompanionController.Instance.OnLearnSelected();
        }
    }

    private void OnAnswerClicked()
    {
        Debug.Log("[JournalUI] Answer/Share clicked");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonClick();
        }

        HideJournal();

        if (CompanionController.Instance != null)
        {
            CompanionController.Instance.OnAnswerSelected();
        }
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnCoinsChanged.RemoveListener(OnCoinsUpdated);
            InventoryManager.Instance.OnTreatsChanged.RemoveListener(OnTreatsUpdated);
        }
    }
}
