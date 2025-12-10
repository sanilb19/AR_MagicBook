using UnityEngine;

public class JournalGestureOpener : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Use simple palm gesture (recommended for VR)")]
    public bool useSimpleGesture = true;

    [Tooltip("Bypass 'WaitingForInput' state check (for testing/development)")]
    public bool bypassStateCheck = false;

    public bool enablePinchToOpen = true;
    public bool enableKeyboardDebug = true;
    public KeyCode debugOpenKey = KeyCode.J;

    [Header("Status")]
    public bool journalIsOpen = false;

    private void Start()
    {
        if (useSimpleGesture)
        {
            if (SimpleHandGestureController.Instance != null)
            {
                SimpleHandGestureController.Instance.OnGestureDetected.AddListener(OnGestureDetected);
                Debug.Log("[JournalGestureOpener] Simple hand gesture enabled (palm up)");
            }
            else
            {
                Debug.LogWarning("[JournalGestureOpener] SimpleHandGestureController not found!");
            }
        }
        else if (enablePinchToOpen)
        {
            if (QuestHandGestureController.Instance != null)
            {
                QuestHandGestureController.Instance.OnPinchDetected.AddListener(OnPinchDetected);
                Debug.Log("[JournalGestureOpener] Quest hand gesture controls enabled");
            }
            else
            {
                Debug.LogWarning("[JournalGestureOpener] QuestHandGestureController not found! Add it to GameManager.");
            }
        }

        if (JournalUI.Instance != null)
        {
            journalIsOpen = JournalUI.Instance.journalPanel != null && JournalUI.Instance.journalPanel.activeSelf;
        }
    }

    private void Update()
    {
        if (enableKeyboardDebug && Input.GetKeyDown(debugOpenKey))
        {
            ToggleJournal();
        }
    }

    private void OnGestureDetected()
    {
        ToggleJournal();
    }

    private void OnPinchDetected()
    {
        if (!enablePinchToOpen) return;

        if (CompanionStateManager.Instance != null && 
            CompanionStateManager.Instance.currentState == CompanionState.WaitingForInput)
        {
            ToggleJournal();
        }
        else
        {
            Debug.Log("[JournalGestureOpener] Cannot open journal - not in waiting state");
        }
    }

    public void ToggleJournal()
    {
        if (JournalUI.Instance == null) return;

        journalIsOpen = JournalUI.Instance.journalPanel != null && JournalUI.Instance.journalPanel.activeSelf;

        if (journalIsOpen)
        {
            JournalUI.Instance.HideJournal();
            Debug.Log("[JournalGestureOpener] Journal closed via gesture");
        }
        else
        {
            if (bypassStateCheck)
            {
                JournalUI.Instance.ShowJournal();
                Debug.Log("[JournalGestureOpener] Journal opened via gesture (bypassing state check)");
            }
            else if (CompanionStateManager.Instance != null && 
                CompanionStateManager.Instance.currentState == CompanionState.WaitingForInput)
            {
                JournalUI.Instance.ShowJournal();
                Debug.Log("[JournalGestureOpener] Journal opened via gesture");
            }
            else
            {
                Debug.Log("[JournalGestureOpener] Cannot open journal - not in waiting state (enable 'Bypass State Check' to override)");
            }
        }
    }

    public void OpenJournal()
    {
        if (JournalUI.Instance != null)
        {
            if (bypassStateCheck)
            {
                JournalUI.Instance.ShowJournal();
            }
            else if (CompanionStateManager.Instance != null && 
                CompanionStateManager.Instance.currentState == CompanionState.WaitingForInput)
            {
                JournalUI.Instance.ShowJournal();
            }
        }
    }

    public void CloseJournal()
    {
        if (JournalUI.Instance != null)
        {
            JournalUI.Instance.HideJournal();
        }
    }

    private void OnDestroy()
    {
        if (useSimpleGesture && SimpleHandGestureController.Instance != null)
        {
            SimpleHandGestureController.Instance.OnGestureDetected.RemoveListener(OnGestureDetected);
        }
        else if (QuestHandGestureController.Instance != null)
        {
            QuestHandGestureController.Instance.OnPinchDetected.RemoveListener(OnPinchDetected);
        }
    }
}
