# Complete Setup Checklist ✅

Use this step-by-step checklist to set up the Companion Adventure System.

## 📋 Pre-Setup Verification

- [ ] Unity 2022.3 project open
- [ ] All scripts in `/Assets/Scripts/` are imported (check Console for errors)
- [ ] Buddy character exists at `/Characters/Buddy` in scene
- [ ] VFX assets exist at `/Assets/EpicVictoryEffects/Prefabs/`

---

## 🎨 STEP 1: Create Energy Shot Prefab (5 min)

### Create the GameObject:
- [ ] **Hierarchy** → Right-click → **3D Object → Sphere**
- [ ] Rename to `EnergyShot`
- [ ] Set Transform Scale to `(0.3, 0.3, 0.3)`

### Create the Material:
- [ ] **Project** → Right-click `/Assets/Materials/` → **Create → Material**
- [ ] Name it `EnergyShotMaterial`
- [ ] Select the material, in Inspector:
  - [ ] Shader: **Standard**
  - [ ] **Albedo** color: R=0.3, G=0.8, B=1.0 (bright cyan)
  - [ ] Check **Emission** checkbox
  - [ ] **Emission** color: R=0.5, G=1.5, B=2.0 (bright glow)
  - [ ] **Metallic**: 0.5
  - [ ] **Smoothness**: 0.8

### Apply and Configure:
- [ ] Drag `EnergyShotMaterial` onto `EnergyShot` sphere
- [ ] Select `EnergyShot`, click **Add Component**
- [ ] Add `EnergyShotEffect` script
- [ ] In Inspector, verify settings (defaults are fine)

### Optional - Add Particles:
- [ ] Right-click `EnergyShot` → **Effects → Particle System**
- [ ] Set **Start Lifetime**: 1
- [ ] Set **Start Speed**: 0.5
- [ ] Set **Start Size**: 0.05
- [ ] Set **Emission → Rate over Time**: 20

### Save as Prefab:
- [ ] Drag `EnergyShot` from Hierarchy to `/Assets/Prefabs/`
- [ ] Delete `EnergyShot` from Hierarchy (we only need the prefab)

✅ **Step 1 Complete!**

---

## 🎬 STEP 2: Configure Buddy Animator (5 min)

### Open Animator Controller:
- [ ] **Project** → Navigate to `/Assets/AnimatorControllers/`
- [ ] Double-click `BuddyController.controller`
- [ ] **Animator window** should open

### Create Parameters:
- [ ] Click **Parameters** tab (left side)
- [ ] Click **+** button → **Trigger**
- [ ] Create these triggers:
  - [ ] `Wave`
  - [ ] `Dance`
  - [ ] `Jump`
  - [ ] `Clap`
  - [ ] `Laugh`
  - [ ] `Idle`

### Create Animation States:
- [ ] Right-click in Animator grid → **Create State → Empty**
- [ ] Name it `Idle`, repeat for each:
  - [ ] `Idle`
  - [ ] `Waving`
  - [ ] `Dancing`
  - [ ] `Jumping`
  - [ ] `Clapping`
  - [ ] `Laughing`

### Assign Animation Clips:
- [ ] Select `Idle` state
- [ ] In Inspector → **Motion** → click circle picker
- [ ] Find and select `/Assets/Animations/Buddy/Idle.fbx`
- [ ] Repeat for each state:
  - [ ] `Waving` → `Waving.fbx`
  - [ ] `Dancing` → `Dancing.fbx`
  - [ ] `Jumping` → `Jumping.fbx`
  - [ ] `Clapping` → `Clapping.fbx`
  - [ ] `Laughing` → `Sit_laughing.fbx`

### Create Transitions:
- [ ] Right-click `Entry` → **Make Transition** → Click `Idle` (set default)
- [ ] Right-click **grid** → **Create State → From New Blend Tree** → Delete it (we need Any State)
- [ ] Find **Any State** node (orange)
- [ ] Right-click **Any State** → **Make Transition** → Click `Waving`
  - [ ] Select the transition arrow
  - [ ] In Inspector → **Conditions** → Click **+**
  - [ ] Set to `Wave`
  - [ ] Uncheck **Has Exit Time**
  - [ ] Set **Transition Duration** to 0.1
- [ ] Repeat transition creation for all states:
  - [ ] Any State → Dancing (Condition: `Dance`)
  - [ ] Any State → Jumping (Condition: `Jump`)
  - [ ] Any State → Clapping (Condition: `Clap`)
  - [ ] Any State → Laughing (Condition: `Laugh`)
  - [ ] Any State → Idle (Condition: `Idle`)

### Return to Idle Transitions:
- [ ] Right-click `Waving` → **Make Transition** → Click `Idle`
  - [ ] Check **Has Exit Time**
  - [ ] Set **Exit Time** to 0.9
- [ ] Repeat for all animated states back to Idle

### Verify:
- [ ] **Entry** connects to `Idle`
- [ ] **Any State** has arrows to all states
- [ ] All states return to `Idle`

✅ **Step 2 Complete!**

---

## 🖼️ STEP 3: Create Journal UI Canvas (10 min)

### Create Base Canvas:
- [ ] **Hierarchy** → Right-click → **UI → Canvas**
- [ ] Rename to `JournalCanvas`
- [ ] Select `JournalCanvas`, in Inspector:
  - [ ] **Canvas Scaler** → UI Scale Mode: **Scale With Screen Size**
  - [ ] Reference Resolution: 1920 x 1080

### Create Journal Panel:
- [ ] Right-click `JournalCanvas` → **UI → Panel**
- [ ] Rename to `JournalPanel`
- [ ] In Inspector:
  - [ ] **Rect Transform** → Anchors: Center
  - [ ] Width: 600, Height: 800
  - [ ] Pos X: 0, Pos Y: 0
  - [ ] Color: Semi-transparent (R=0.1, G=0.1, B=0.2, A=0.9)

### Create Title Text:
- [ ] Right-click `JournalPanel` → **UI → Text - TextMeshPro**
- [ ] If prompted, import TMP Essentials
- [ ] Rename to `TitleText`
- [ ] Set text to: `"Adventure Journal"`
- [ ] **Rect Transform**: Anchor to top, Width: 500, Height: 80, Pos Y: -50
- [ ] **Font Size**: 48, **Alignment**: Center

### Create Inventory Display Container:
- [ ] Right-click `JournalPanel` → **UI → Panel**
- [ ] Rename to `InventoryDisplay`
- [ ] **Rect Transform**: Anchor to top, Width: 500, Height: 60, Pos Y: -140
- [ ] Add Component → **Horizontal Layout Group**
  - [ ] Check **Child Force Expand**: Width & Height
  - [ ] Spacing: 20

### Create Coin Text:
- [ ] Right-click `InventoryDisplay` → **UI → Text - TextMeshPro**
- [ ] Rename to `CoinText`
- [ ] Text: `"Coins: 0"`
- [ ] **Font Size**: 32, **Alignment**: Center

### Create Treat Text:
- [ ] Right-click `InventoryDisplay` → **UI → Text - TextMeshPro**
- [ ] Rename to `TreatText`
- [ ] Text: `"Treats: 0"`
- [ ] **Font Size**: 32, **Alignment**: Center

### Create Buttons Container:
- [ ] Right-click `JournalPanel` → **UI → Panel**
- [ ] Rename to `ButtonsContainer`
- [ ] **Rect Transform**: Anchor to center, Width: 500, Height: 500, Pos Y: -50
- [ ] Background: Transparent (A=0)
- [ ] Add Component → **Vertical Layout Group**
  - [ ] Spacing: 15
  - [ ] **Child Force Expand**: Width only
  - [ ] **Child Control Size**: Height only

### Create 5 Buttons:
- [ ] Right-click `ButtonsContainer` → **UI → Button - TextMeshPro**
- [ ] Rename to `ContinueButton`
- [ ] Select child **Text (TMP)**, set text to: `"Continue"`
- [ ] **Font Size**: 28
- [ ] **Repeat 4 more times:**
  - [ ] `GiveTreatButton` - Text: `"Give a Treat 🍬"`
  - [ ] `DoTaskButton` - Text: `"Do a Task ✓"`
  - [ ] `LearnButton` - Text: `"Learn Something 📚"`
  - [ ] `AnswerButton` - Text: `"Answer/Share 💬"`

### Add JournalUI Script:
- [ ] Select `JournalCanvas`
- [ ] **Add Component** → Search `JournalUI`
- [ ] Drag references from Hierarchy:
  - [ ] **Journal Panel** → `JournalPanel`
  - [ ] **Coin Text** → `CoinText`
  - [ ] **Treat Text** → `TreatText`
  - [ ] **Continue Button** → `ContinueButton`
  - [ ] **Give Treat Button** → `GiveTreatButton`
  - [ ] **Do Task Button** → `DoTaskButton`
  - [ ] **Learn Button** → `LearnButton`
  - [ ] **Answer Button** → `AnswerButton`

✅ **Step 3 Complete!**

---

## 🎮 STEP 4: Setup GameManager GameObject (5 min)

### Create GameManager:
- [ ] **Hierarchy** → Right-click → **Create Empty**
- [ ] Rename to `GameManager`
- [ ] Position: (0, 0, 0)

### Add Core Components:
- [ ] Select `GameManager`
- [ ] **Add Component** → `CompanionController`
- [ ] **Add Component** → `InventoryManager`
- [ ] **Add Component** → `RewardSystem`
- [ ] **Add Component** → `Audio Source`

### Configure CompanionController:
- [ ] Find **Companion GameObject** field
- [ ] Drag `/Characters/Buddy` from Hierarchy
- [ ] Find **Energy Shot Prefab** field
- [ ] Drag `/Assets/Prefabs/EnergyShot` from Project
- [ ] Find **Audio Source** field
- [ ] Drag the Audio Source component (click the component itself)

### Configure RewardSystem:
- [ ] Find **Coin Prefab** field
- [ ] Navigate to `/Assets/EpicVictoryEffects/Prefabs/BG_Effects/`
- [ ] Drag `Coin_01.prefab` to field
- [ ] Find **Confetti Prefab** field
- [ ] Drag `Confetti_01.prefab` to field
- [ ] Find **Reward Audio Source** field
- [ ] Drag the same Audio Source component from GameManager

### Optional - Add Testing Components:
- [ ] **Add Component** → `DebugInventoryController` (keyboard shortcuts)
- [ ] **Add Component** → `SceneSetupValidator` (validation)

✅ **Step 4 Complete!**

---

## 👤 STEP 5: Setup Buddy Character (2 min)

### Add Companion Animator:
- [ ] **Hierarchy** → Select `/Characters/Buddy`
- [ ] **Add Component** → `CompanionAnimator`
- [ ] **Animator** field should auto-fill (if not, drag Animator component)
- [ ] Verify Animator Controller is assigned to `BuddyController`

### Optional - Add Sound Triggers:
- [ ] **Add Component** → `AnimationSoundTrigger`
- [ ] Audio Source should auto-create
- [ ] Assign sound clips when you have them

✅ **Step 5 Complete!**

---

## 🎵 STEP 6: Audio Setup (Optional - 3 min)

### Create Audio Folder:
- [ ] **Project** → Right-click `/Assets/` → **Create → Folder**
- [ ] Name it `Audio`

### Import Your Sounds:
- [ ] Drag audio files into `/Assets/Audio/`
- [ ] Recommended sounds:
  - [ ] Welcome chime
  - [ ] Energy shot sparkle
  - [ ] Coin collection
  - [ ] Confetti pop
  - [ ] Button click

### Assign to Components:
- [ ] Select `GameManager`
- [ ] In **CompanionController**:
  - [ ] Drag sounds to **Welcome Sound** and **Energy Shot Sound**
- [ ] In **RewardSystem**:
  - [ ] Drag sounds to **Coin Sound** and **Confetti Sound**

✅ **Step 6 Complete!**

---

## ✅ FINAL VALIDATION

### Run Validator:
- [ ] Select `GameManager`
- [ ] Find `SceneSetupValidator` component
- [ ] Right-click component → **Validate Scene Setup**
- [ ] Check Console for any ❌ errors
- [ ] Fix any missing references

### Visual Check:
- [ ] GameManager exists with 3-4 components
- [ ] JournalCanvas exists with JournalUI
- [ ] Buddy has CompanionAnimator
- [ ] All references are assigned (no "None" fields)

### Test in Play Mode:
- [ ] Click **Play** button
- [ ] Watch console for welcome sequence logs
- [ ] Buddy should wave
- [ ] Energy shot should appear (spinning sphere)
- [ ] Journal should open
- [ ] Click buttons to test flow

### Keyboard Test (if DebugInventoryController added):
- [ ] Press **C** to add coins
- [ ] Press **T** to add treats
- [ ] Press **J** to show journal
- [ ] Press **R** to reset

✅ **ALL SETUP COMPLETE!** 🎉

---

## 🐛 Troubleshooting

**Nothing happens in Play Mode:**
- Check Console for errors
- Verify CompanionController has all references
- Check Buddy has Animator with Controller assigned

**Animations don't play:**
- Open Animator window with Buddy selected
- Click Play, trigger parameters manually to test
- Verify transitions exist from Any State

**UI doesn't show:**
- Check JournalCanvas is active
- Verify Camera has UI layer visible
- Check JournalUI has all references

**Rewards don't spawn:**
- Verify prefabs are assigned in RewardSystem
- Check if prefabs exist at specified paths
- Look for errors in Console

**Still having issues:**
- Re-run SceneSetupValidator
- Check README.md for component details
- Verify all scripts compiled without errors
