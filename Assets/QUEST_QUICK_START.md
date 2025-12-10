# 🚀 Quest VR - Quick Start (30 Minutes)

Get your VR Companion Adventure running on Meta Quest in 30 minutes!

---

## ✅ PREREQUISITES

- [ ] Unity 2022.3+ installed
- [ ] Meta Quest 2, 3, or Pro headset
- [ ] USB-C cable
- [ ] This project open in Unity

---

## 📦 PART 1: Install Meta XR SDK (10 min)

### Step 1: Open Package Manager
1. **Window → Package Manager**
2. Wait for it to load

### Step 2: Add Meta XR SDK
1. Click **➕ Add package from git URL**
2. Or go to **My Assets** tab
3. Search: **Meta XR All-in-One SDK**
4. Click **Download** → **Import**

**Alternative:** Download from Asset Store
- https://assetstore.unity.com/packages/tools/integration/meta-xr-all-in-one-sdk-269657

### Step 3: Import Required Components
When import window appears, select:
- ✅ Core SDK
- ✅ Interaction SDK  
- ✅ Platform SDK
- ⬜ Samples (optional)

Click **Import** and wait (~5 minutes)

---

## ⚙️ PART 2: Configure XR Settings (5 min)

### Step 1: Open XR Plugin Management
**Edit → Project Settings → XR Plugin Management**

### Step 2: Android Tab
1. Click **Android** tab (Android icon)
2. **Disable:** ⬜ ARCore (uncheck!)
3. **Enable:** ✅ Oculus

### Step 3: Oculus Settings
1. Click **Oculus** in left sidebar
2. **Target Devices:**
   - ✅ Quest 2
   - ✅ Quest 3
   - ✅ Quest Pro
3. **Hand Tracking Support:** Controllers and Hands
4. **Hand Tracking Frequency:** High
5. **Stereo Rendering Mode:** Multiview

**Done!** Close Project Settings.

---

## 🎮 PART 3: Setup Scene (3 min)

### Step 1: Open Main Scene
**Project → Assets/VisionPilot/Scenes/VPDemoScene**
Double-click to open

### Step 2: Remove AR Camera
1. Find **AR Session Root** or **AR Camera** in Hierarchy
2. **Right-click → Delete** (or disable it)

### Step 3: Add VR Camera Rig
1. **Right-click in Hierarchy**
2. **XR → OVR Camera Rig**
3. Done! Camera, hands, controllers all configured automatically

**Verify:**
- Should see **OVRCameraRig** in hierarchy
- Has **TrackingSpace**, **LeftHandAnchor**, **RightHandAnchor** children

---

## 🛠️ PART 4: Update GameManager (2 min)

### Option A: Use Auto-Setup Tool
1. **Tools → Companion Adventure → Complete Auto-Setup**
2. Tool will add **QuestHandGestureController** automatically

### Option B: Manual Setup
1. Select **GameManager** in Hierarchy
2. **Add Component → Quest Hand Gesture Controller**
3. Settings:
   - Pinch Threshold: **0.03**
   - Hand Selection: **Both**
   - Show Debug Logs: ✅ (for testing)

**Verify:** QuestHandGestureController component is on GameManager

---

## 🥽 PART 5: Enable Developer Mode on Quest (3 min)

### Step 1: Create Developer Account
1. Go to: https://developer.oculus.com/
2. Sign in with your Meta/Facebook account
3. Accept terms
4. Create organization (can be your name)

### Step 2: Enable in Quest App
1. Open **Meta Quest mobile app** on phone
2. **Menu → Devices → Select your Quest**
3. **Developer Mode** toggle → **ON**
4. Headset will restart

### Step 3: Connect Quest
1. Put USB-C cable in Quest and PC
2. Put on headset
3. **Allow USB Debugging?** → ✅ Always allow → **OK**

### Step 4: Verify Connection
Open Terminal/Command Prompt:
```bash
adb devices
```
Should show your Quest device ID.

---

## 🏗️ PART 6: Build Settings (2 min)

### Step 1: Open Build Settings
**File → Build Settings**

### Step 2: Configure
1. **Platform:** Android (if not, click **Switch Platform**)
2. **Texture Compression:** ASTC
3. **Run Device:** Select your Quest from dropdown
4. **Development Build:** ✅ (for testing)

### Step 3: Player Settings
Click **Player Settings** button:

**Essential Settings:**
- **Package Name:** `com.yourname.companionquest` (must be unique!)
- **Minimum API Level:** Android 12.0 (API 32) ⚠️ REQUIRED!
- **Scripting Backend:** IL2CPP
- **Target Architectures:** ✅ ARM64 only

**Verify XR Settings:**
- **Stereo Rendering Mode:** Multiview

Close Player Settings.

### Step 4: Add Scene
**Scenes In Build:**
- Click **Add Open Scenes**
- ✅ Ensure checkbox is checked

---

## 🚀 PART 7: Build and Run! (5 min)

### Step 1: Build
1. **Build and Run** button
2. Save location: `/Builds/QuestBuild/CompanionQuest.apk`
3. ⏱️ Wait 5-15 minutes (first build is slower)

### Step 2: Test in Headset
1. **Put on Quest headset**
2. App should launch automatically
3. **Remove controllers** (set them down)
4. **Make pinch gesture** (thumb + index finger touch)
5. **Journal should open!** 🎉

---

## 🎮 CONTROLS REFERENCE

### Hand Tracking Mode:
- **Pinch gesture** → Open/Close journal
- **UI buttons** → Point and pinch to click

### Controller Mode:
- **A button** → Open journal
- **B button** → Close journal
- **Trigger** → Click UI buttons

### Debug (Editor):
- **J key** → Toggle journal
- **P key** or **Space** → Simulate pinch
- **C key** → Add 50 coins
- **T key** → Add 5 treats
- **R key** → Reset inventory

---

## ✅ VERIFICATION CHECKLIST

After build completes, verify:

- [ ] App installed on Quest (check "Unknown Sources")
- [ ] VR environment loads
- [ ] Companion character appears
- [ ] Hand tracking works (can see virtual hands)
- [ ] Pinch gesture opens journal
- [ ] UI buttons respond to pinch
- [ ] Sounds play
- [ ] Particle effects spawn
- [ ] No crashes or major lag

---

## 🐛 QUICK TROUBLESHOOTING

**"Oculus not found in XR Plugin Management"**
→ Install Meta XR SDK from Asset Store

**"Build fails with IL2CPP error"**
→ Install IL2CPP module via Unity Hub

**"Quest not detected"**
→ Enable Developer Mode, connect USB, allow debugging

**"Hand tracking not working"**
→ Enable in Quest: Settings → Movement Tracking → Hand Tracking

**"App crashes on launch"**
→ Check Oculus plugin enabled, verify API level 29+

**"No sound"**
→ Check Quest volume, verify SoundManager exists

**"Can't find OVRCameraRig"**
→ Right-click Hierarchy → XR → OVR Camera Rig

---

## 📚 NEXT STEPS

### Still Need to Configure:
1. ⚠️ **Create Energy Shot prefab** (5 min)
   - See `/Assets/Scripts/SETUP_CHECKLIST.md` Step 1
2. ⚠️ **Configure Animator** (5 min)
   - See `/Assets/Scripts/SETUP_CHECKLIST.md` Step 2

### These work out of the box:
- ✅ Sound system (100+ sounds)
- ✅ Inventory & rewards
- ✅ Journal UI
- ✅ Hand tracking
- ✅ Voice backend (optional)
- ✅ State management

---

## 🏆 READY FOR HACKATHON?

**See full demo prep guide:**
→ `/Assets/Scripts/HACKATHON_READY.md`

**Need Quest-specific optimizations?**
→ `/Assets/QUEST_BUILD_GUIDE.md`

**Want to understand the conversion?**
→ `/Assets/QUEST_CONVERSION_GUIDE.md`

---

## ⏱️ TIME BREAKDOWN

| Task | Time |
|------|------|
| Install Meta XR SDK | 10 min |
| Configure XR settings | 5 min |
| Setup scene | 3 min |
| Update GameManager | 2 min |
| Enable Quest dev mode | 3 min |
| Build settings | 2 min |
| Build and test | 5 min |
| **TOTAL** | **30 min** |

---

**🎉 DONE! Your VR companion is ready for Quest!**

**Issues?** Check troubleshooting section above or full guides in `/Assets/`

**Good luck! 🚀🥽**
