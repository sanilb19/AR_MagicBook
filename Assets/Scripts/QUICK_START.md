# ⚡ QUICK START GUIDE

**Get your Companion Adventure System running in under 30 minutes!**

---

## 🚀 EXPRESS SETUP (Fastest Path)

### Method 1: Auto-Setup (Recommended - 15 min)

1. **Run Auto-Setup**
   - Unity Menu → **Tools → Companion Adventure → Complete Auto-Setup**
   - Click "Yes" to confirm
   - This creates GameManager + Journal UI automatically!

2. **Create Energy Shot Prefab** (5 min)
   - Create 3D Sphere, scale to (0.3, 0.3, 0.3)
   - Create glowing material (cyan + emission)
   - Add `EnergyShotEffect` component
   - Save to `/Assets/Prefabs/EnergyShot.prefab`
   - See SETUP_CHECKLIST.md Step 1 for details

3. **Configure Animator** (5 min)
   - Open `/Assets/AnimatorControllers/BuddyController.controller`
   - Add trigger parameters: Wave, Dance, Jump, Clap, Laugh, Idle
   - Create states with animations
   - Add transitions from Any State
   - See SETUP_CHECKLIST.md Step 2 for details

4. **Final Touches** (5 min)
   - Assign Energy Shot prefab to CompanionController
   - Right-click SceneSetupValidator → "Validate Scene Setup"
   - Fix any errors shown in console

5. **PLAY!** 🎮
   - Hit Play button
   - Watch your companion come to life!

---

### Method 2: Individual Tools (20 min)

If you prefer step-by-step:

1. **Tools → Companion Adventure → Create GameManager**
2. **Tools → Companion Adventure → Create Journal UI**
3. Follow steps 2-5 from Method 1

---

### Method 3: Manual Setup (25 min)

Follow the complete **SETUP_CHECKLIST.md** for full control.

---

## 🎮 TESTING YOUR SETUP

### Keyboard Shortcuts (Debug Mode)
Press these keys in Play Mode:
- **C** - Add 50 coins
- **T** - Add 5 treats  
- **R** - Reset inventory to 0
- **J** - Show journal menu

### Expected Sequence
1. ✅ Buddy appears and waves
2. ✅ "Welcome! Let's start our adventure!" displays
3. ✅ Glowing energy shot appears (spinning)
4. ✅ Journal UI opens with menu

### Test Each Button
- **Do a Task** → Buddy dances → Confetti + coins
- **Give a Treat** → Buddy happy reaction → Rewards
- **Learn** → Buddy claps → Rewards
- **Answer** → Buddy claps → Rewards

---

## 📦 WHAT YOU GET

### 11 Scripts Ready to Use:
1. **InventoryManager** - Track coins/treats
2. **RewardSystem** - Spawn VFX rewards
3. **CompanionAnimator** - Control animations
4. **JournalUI** - Menu interface
5. **CompanionController** - Main orchestrator
6. **EnergyShotEffect** - Energy VFX
7. **AIMessageUI** - Message display (updated)
8. **DebugInventoryController** - Testing shortcuts
9. **SceneSetupValidator** - Validate setup
10. **AnimationSoundTrigger** - Animation audio
11. **Editor Helpers** - Auto-setup tools

### Editor Tools:
- **Complete Auto-Setup** - One-click setup
- **Create GameManager** - Auto-configure manager
- **Create Journal UI** - Auto-build interface

---

## 🎨 CUSTOMIZATION QUICK TIPS

### Change Reward Amounts:
Select GameManager → RewardSystem component → Change values

### Change Messages:
Select GameManager → CompanionController → Edit welcome message

### Change UI Colors:
Select JournalCanvas → JournalPanel → Adjust color

### Add Your Audio:
Import sounds to `/Assets/Audio/`
Assign in GameManager components

---

## 🐛 TROUBLESHOOTING

### Nothing happens in Play Mode
→ Run SceneSetupValidator (right-click component)
→ Check Console for red errors

### Buddy doesn't animate
→ Check Animator has BuddyController assigned
→ Verify trigger parameters exist

### UI doesn't show
→ Check JournalCanvas is active in Hierarchy
→ Verify all references in JournalUI component

### Still stuck?
→ Read SETUP_CHECKLIST.md for detailed steps
→ Read README.md for system documentation

---

## 📚 DOCUMENTATION

- **QUICK_START.md** ← You are here! (Express setup)
- **SETUP_CHECKLIST.md** - Step-by-step checklist
- **README.md** - Full system documentation
- **100-Minute Implementation Plan** (Page) - Project overview

---

## 🎯 YOU'RE READY!

**The system is 100% code-complete.**

Just follow Method 1 above and you'll have a fully functional companion adventure system in ~15 minutes!

**Let's cook! 🔥**
