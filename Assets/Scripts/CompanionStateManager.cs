using UnityEngine;

public enum CompanionState
{
    Idle,
    Welcome,
    ShowingEnergyShot,
    WaitingForInput,
    ExecutingTask,
    GivingTreat,
    Learning,
    Answering,
    Celebrating
}

public class CompanionStateManager : MonoBehaviour
{
    public static CompanionStateManager Instance { get; private set; }

    [Header("Current State")]
    public CompanionState currentState = CompanionState.Idle;

    [Header("State History")]
    public bool trackHistory = true;
    public int maxHistoryCount = 10;

    private System.Collections.Generic.List<CompanionState> stateHistory = new System.Collections.Generic.List<CompanionState>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SetState(CompanionState newState)
    {
        if (currentState == newState) return;

        CompanionState previousState = currentState;
        currentState = newState;

        if (trackHistory)
        {
            stateHistory.Add(newState);
            if (stateHistory.Count > maxHistoryCount)
            {
                stateHistory.RemoveAt(0);
            }
        }

        Debug.Log($"[CompanionState] {previousState} → {newState}");
        OnStateChanged(previousState, newState);
    }

    private void OnStateChanged(CompanionState from, CompanionState to)
    {
        switch (to)
        {
            case CompanionState.WaitingForInput:
                if (JournalUI.Instance != null && from != CompanionState.Idle)
                {
                    JournalUI.Instance.ShowJournal();
                }
                break;

            case CompanionState.ExecutingTask:
            case CompanionState.GivingTreat:
            case CompanionState.Learning:
            case CompanionState.Answering:
                if (JournalUI.Instance != null)
                {
                    JournalUI.Instance.HideJournal();
                }
                break;
        }
    }

    public bool IsInState(CompanionState state)
    {
        return currentState == state;
    }

    public bool CanAcceptInput()
    {
        return currentState == CompanionState.WaitingForInput;
    }

    public string GetStateHistory()
    {
        if (stateHistory.Count == 0) return "No history";

        string history = "State History:\n";
        for (int i = 0; i < stateHistory.Count; i++)
        {
            history += $"{i + 1}. {stateHistory[i]}\n";
        }
        return history;
    }

    [ContextMenu("Print State History")]
    public void PrintStateHistory()
    {
        Debug.Log(GetStateHistory());
    }
}
