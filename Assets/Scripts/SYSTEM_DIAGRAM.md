# 🎨 System Visual Diagrams

## Component Hierarchy

```
┌─────────────────────────────────────────────────────────────┐
│                      SCENE HIERARCHY                        │
└─────────────────────────────────────────────────────────────┘

GameManager
  ├── CompanionController ────────┐
  ├── CompanionStateManager       │ Main
  ├── InventoryManager            │ Control
  ├── RewardSystem                │ Systems
  ├── DebugInventoryController    │
  ├── SceneSetupValidator         │
  └── AudioSource ────────────────┘

Characters/
  └── Buddy
      ├── Animator (BuddyController.controller)
      ├── CompanionAnimator ──────── Animation Control
      └── AnimationSoundTrigger ──── Optional Audio

JournalCanvas (UI)
  ├── JournalUI ──────────────────── UI Controller
  └── JournalPanel
      ├── TitleText
      ├── InventoryDisplay
      │   ├── CoinText
      │   └── TreatText
      └── ButtonsContainer
          ├── ContinueButton
          ├── GiveTreatButton
          ├── DoTaskButton
          ├── LearnButton
          └── AnswerButton

AIHUD_Canvas (Existing)
  └── AIMessagePanel
      └── AIMessageUI ────────────── Message Display
```

---

## Data Flow Diagram

```
┌──────────────────────────────────────────────────────────────┐
│                        USER INPUT                            │
└──────────────────┬───────────────────────────────────────────┘
                   │
                   ▼
         ┌─────────────────┐
         │   JournalUI     │
         │  (Button Click) │
         └────────┬────────┘
                  │
                  ▼
      ┌───────────────────────┐
      │ CompanionController   │ ◄──── Reads state from
      │  (Action Sequence)    │       CompanionStateManager
      └─┬──────────┬────────┬─┘
        │          │        │
        ▼          ▼        ▼
   ┌─────────┐ ┌──────┐ ┌──────────────┐
   │Companion│ │ AI   │ │RewardSystem  │
   │Animator │ │Msg UI│ │(Spawn VFX)   │
   └────┬────┘ └──────┘ └──────┬───────┘
        │                       │
        │                       ▼
        │              ┌─────────────────┐
        │              │InventoryManager │
        │              │  (Add Rewards)  │
        │              └────────┬────────┘
        │                       │
        │                       ▼
        │              ┌─────────────────┐
        │              │   JournalUI     │
        │              │ (Update Display)│
        │              └─────────────────┘
        │
        ▼
   ┌─────────┐
   │ Buddy   │
   │Animator │
   └─────────┘
```

---

## State Machine Diagram

```
┌────────────────────────────────────────────────────────────┐
│            COMPANION STATE MACHINE                         │
└────────────────────────────────────────────────────────────┘

     START
       │
       ▼
   ┌────────┐
   │  Idle  │
   └───┬────┘
       │ Scene loads
       ▼
  ┌─────────┐
  │ Welcome │ ──── Buddy waves, shows message
  └────┬────┘
       │
       ▼
┌──────────────────┐
│ShowingEnergyShot │ ──── Spinning glowing sphere
└────────┬─────────┘
         │
         ▼
   ┌──────────────┐
   │WaitingForInput│◄────────────┐
   └──────┬────────┘             │
          │                      │
          ▼                      │
   ┌─────────────────────┐      │
   │  User Selects:      │      │
   │  1. Task            │      │
   │  2. Treat           │      │
   │  3. Learn           │      │
   │  4. Answer          │      │
   │  5. Continue        │      │
   └──┬──────────────────┘      │
      │                         │
      ▼                         │
┌──────────────┐                │
│ExecutingTask │                │
│GivingTreat   │                │
│Learning      │──── Action     │
│Answering     │     Sequence   │
└──────┬───────┘                │
       │                        │
       ▼                        │
  ┌────────────┐                │
  │Celebrating │──── VFX spawn  │
  └─────┬──────┘                │
        │                       │
        └───────────────────────┘
            Return to journal
```

---

## Sequence Diagrams

### Welcome Sequence

```
User          Companion      Energy    AIMessage   Journal
             Controller      Shot         UI         UI
 │               │            │            │          │
 │ Enter Scene   │            │            │          │
 ├──────────────>│            │            │          │
 │               │ State:     │            │          │
 │               │ Welcome    │            │          │
 │               │            │            │          │
 │               │ Trigger    │            │          │
 │               │ Wave Anim  │            │          │
 │               ├───────────>Buddy        │          │
 │               │            │            │          │
 │               │ Show Msg   │            │          │
 │               ├────────────┼───────────>│          │
 │               │            │  "Welcome!"│          │
 │               │            │            │          │
 │               │ State:     │            │          │
 │               │ ShowingShot│            │          │
 │               │            │            │          │
 │               │ Spawn      │            │          │
 │               ├───────────>│            │          │
 │               │          (spin)         │          │
 │               │          (glow)         │          │
 │               │            │            │          │
 │               │ Destroy    │            │          │
 │               ├───────────>│            │          │
 │               │            │            │          │
 │               │ State:     │            │          │
 │               │ Waiting    │            │          │
 │               │            │            │          │
 │               │ Show UI    │            │          │
 │               ├────────────┼────────────┼─────────>│
 │               │            │            │       (open)
 │               │            │            │          │
```

### Task Completion Sequence

```
User        Journal  Companion   Companion   Reward    Inventory
             UI      Controller  Animator    System    Manager
 │           │           │           │           │          │
 │ Click     │           │           │           │          │
 │ "Task"    │           │           │           │          │
 ├──────────>│           │           │           │          │
 │           │ OnTask()  │           │           │          │
 │           ├──────────>│           │           │          │
 │           │ Hide UI   │           │           │          │
 │           │<──────────┤           │           │          │
 │           │           │ State:    │           │          │
 │           │           │ Executing │           │          │
 │           │           │           │           │          │
 │           │           │ Trigger   │           │          │
 │           │           │ Dance     │           │          │
 │           │           ├──────────>│           │          │
 │           │           │         (dance)       │          │
 │           │           │           │           │          │
 │           │           │ State:    │           │          │
 │           │           │ Celebrating           │          │
 │           │           │           │           │          │
 │           │           │ Spawn     │           │          │
 │           │           │ Rewards   │           │          │
 │           │           ├───────────┼──────────>│          │
 │           │           │           │   (confetti)         │
 │           │           │           │   (coins)│          │
 │           │           │           │          │          │
 │           │           │           │ Add      │          │
 │           │           │           │ Rewards  │          │
 │           │           ├───────────┼──────────┼─────────>│
 │           │           │           │          │  +10 coins
 │           │           │           │          │  +1 treat
 │           │           │           │          │          │
 │           │<──────────┼───────────┼──────────┼──────────┤
 │           │  Update   │           │          │ (event)  │
 │           │  Display  │           │          │          │
 │           │           │ State:    │          │          │
 │           │           │ Waiting   │          │          │
 │           │           │           │          │          │
 │           │ Show UI   │           │          │          │
 │           │<──────────┤           │          │          │
 │           │           │           │          │          │
```

---

## Event Flow

```
┌──────────────────────────────────────────────────────────┐
│                    EVENT SYSTEM                          │
└──────────────────────────────────────────────────────────┘

InventoryManager Events:
  OnCoinsChanged ────────┐
  OnTreatsChanged ───────┼─────> JournalUI.UpdateDisplay()
                         │
                         └─────> (Any other listeners)

User Button Clicks:
  ContinueButton ────────> JournalUI.OnContinueClicked()
  GiveTreatButton ───────> JournalUI.OnGiveTreatClicked()
  DoTaskButton ──────────> JournalUI.OnDoTaskClicked()
  LearnButton ───────────> JournalUI.OnLearnClicked()
  AnswerButton ──────────> JournalUI.OnAnswerClicked()
                                   │
                                   ▼
                          CompanionController.OnXXXSelected()
                                   │
                                   ▼
                          Execute Action Sequence
```

---

## Animation Flow

```
┌──────────────────────────────────────────────────────────┐
│                  ANIMATION SYSTEM                        │
└──────────────────────────────────────────────────────────┘

CompanionController          CompanionAnimator
       │                            │
       │ PlayWave()                 │
       ├───────────────────────────>│
       │                            │ SetTrigger("Wave")
       │                            ├────────────────────>
       │                            │         Animator
       │                            │            │
       │                            │            ▼
       │                            │    Any State ──┐
       │                            │         │      │
       │                            │         ▼      │
       │                            │    ┌────────┐  │
       │                            │    │ Waving │  │
       │                            │    └───┬────┘  │
       │                            │        │       │
       │                            │        ▼       │
       │                            │    ┌────────┐  │
       │                            │    │  Idle  │<─┘
       │                            │    └────────┘
       │                            │
       │ PlayExcitedReaction()      │
       ├───────────────────────────>│
       │                            │ Random(Dance/Jump/Clap)
       │                            │
```

---

## Prefab Dependencies

```
┌──────────────────────────────────────────────────────────┐
│                  ASSET REFERENCES                        │
└──────────────────────────────────────────────────────────┘

GameManager/CompanionController
  ├── companionGameObject ──────> /Characters/Buddy
  ├── energyShotPrefab ─────────> /Assets/Prefabs/EnergyShot
  └── audioSource ──────────────> AudioSource component

GameManager/RewardSystem
  ├── coinPrefab ───────────────> EpicVictoryEffects/.../Coin_01
  ├── confettiPrefab ───────────> EpicVictoryEffects/.../Confetti_01
  └── rewardAudioSource ────────> AudioSource component

Characters/Buddy/Animator
  └── controller ───────────────> BuddyController.controller

BuddyController.controller
  ├── Idle state ───────────────> Animations/Buddy/Idle.fbx
  ├── Waving state ─────────────> Animations/Buddy/Waving.fbx
  ├── Dancing state ────────────> Animations/Buddy/Dancing.fbx
  ├── Jumping state ────────────> Animations/Buddy/Jumping.fbx
  ├── Clapping state ───────────> Animations/Buddy/Clapping.fbx
  └── Laughing state ───────────> Animations/Buddy/Sit_laughing.fbx

JournalCanvas/JournalUI
  ├── journalPanel ─────────────> JournalPanel GameObject
  ├── coinText ─────────────────> CoinText (TextMeshProUGUI)
  ├── treatText ────────────────> TreatText (TextMeshProUGUI)
  ├── continueButton ───────────> ContinueButton
  ├── giveTreatButton ──────────> GiveTreatButton
  ├── doTaskButton ─────────────> DoTaskButton
  ├── learnButton ──────────────> LearnButton
  └── answerButton ─────────────> AnswerButton
```

---

## Memory Architecture

```
┌──────────────────────────────────────────────────────────┐
│              SINGLETON INSTANCES (DontDestroyOnLoad)     │
└──────────────────────────────────────────────────────────┘

Global Singletons:
  InventoryManager.Instance ────> Persists between scenes
  CompanionController.Instance ──> Persists between scenes

Scene Singletons:
  JournalUI.Instance ────────────> Scene-specific
  AIMessageUI.Instance ──────────> Scene-specific
  RewardSystem.Instance ─────────> Scene-specific
  CompanionStateManager.Instance ─> Scene-specific

Persistent Data:
  PlayerPrefs["PlayerCoins"] ────> Saved to disk
  PlayerPrefs["PlayerTreats"] ───> Saved to disk
```

---

## Performance Considerations

```
Update Loops:
  ✅ EnergyShotEffect.Update() ──────> Rotation/bobbing (lightweight)
  ✅ AIMessageUI.Update() ───────────> Timer countdown (lightweight)
  ✅ DebugInventoryController.Update()> Input checking (debug only)

Event-Driven (No Update):
  ✅ InventoryManager ───────────────> Events only
  ✅ RewardSystem ───────────────────> Coroutines only
  ✅ CompanionController ────────────> Coroutines only
  ✅ JournalUI ──────────────────────> Events + button clicks

Memory:
  ✅ VFX auto-destroy after duration
  ✅ No memory leaks
  ✅ Proper singleton cleanup
```

---

## Extension Points

```
┌──────────────────────────────────────────────────────────┐
│              HOW TO EXTEND THE SYSTEM                    │
└──────────────────────────────────────────────────────────┘

Add New Action:
  1. JournalUI ─────────────> Add new button + handler
  2. CompanionController ───> Add new sequence coroutine
  3. CompanionStateManager ─> Add new state (optional)

Add New Animation:
  1. Animator Controller ───> Add trigger parameter
  2. Animator Controller ───> Create new state
  3. CompanionAnimator ─────> Add PlayXXX() method

Add New Reward Type:
  1. RewardSystem ──────────> Add new prefab reference
  2. RewardSystem ──────────> Add spawn method
  3. CompanionController ───> Call in sequence

Add New Resource:
  1. InventoryManager ──────> Add new variable + events
  2. JournalUI ────────────> Add new UI text
  3. RewardSystem ─────────> Add new reward method
```

---

This diagram helps visualize the entire system architecture!
