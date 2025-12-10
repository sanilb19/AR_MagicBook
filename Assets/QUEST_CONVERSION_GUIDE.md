# 🥽 Quest VR Conversion Guide

Converting AR Companion Adventure to Meta Quest VR.

---

## 📦 STEP 1: Install Meta XR Packages (5 minutes)

### Option A: Meta XR All-in-One SDK (Recommended)

1. **Download Meta XR SDK:**
   - Go to: https://assetstore.unity.com/packages/tools/integration/meta-xr-all-in-one-sdk-269657
   - Click **Add to My Assets**
   - Open **Package Manager** in Unity
   - **My Assets** tab → Search "Meta XR All-in-One SDK"
   - Click **Download** → **Import**

2. **Import Required Components:**
   - ✅ Meta XR Core SDK
   - ✅ Meta XR Interaction SDK
   - ✅ Meta XR Platform SDK
   - ⬜ Samples (optional)
   - Click **Import**

### Option B: OpenXR (Alternative)

1. **Window → Package Manager**
2. **Unity Registry** → Search "XR Plugin Management"
3. Install **XR Plugin Management**
4. Install **OpenXR Plugin**
5. **Edit → Project Settings → XR Plugin Management**
6. **Android tab** → Enable **OpenXR**
7. Add **Oculus Touch Controller Profile**

**Recommended:** Use **Meta XR All-in-One SDK** for best Quest support!

---

## ⚙️ STEP 2: Configure XR Plugin Management (2 minutes)

1. **Edit → Project Settings → XR Plugin Management**

2. **Click Android tab** (Android icon)

3. **Disable:**
   - ⬜ ARCore (uncheck this!)

4. **Enable:**
   - ✅ Oculus (if using Meta XR SDK)
   - OR ✅ OpenXR (if using OpenXR)

5. **Oculus Settings** (if using Meta XR):
   - Click **Oculus** in left panel
   - Target Devices: ✅ Quest 2, ✅ Quest 3, ✅ Quest Pro
   - Hand Tracking Support: **Controllers and Hands**
   - Hand Tracking Frequency: **High**

---

## 🎮 STEP 3: Replace Hand Tracking Script (CRITICAL)

**Current:** `HandGestureController.cs` uses ARCore (won't work on Quest!)

**Action:** I'll create a new Quest-compatible version for you!

---

## 📷 STEP 4: Setup VR Camera (3 minutes)

### Remove AR Camera:

1. Find **AR Camera** in scene hierarchy
2. Delete or disable it

### Add Quest Camera Rig:

**If using Meta XR SDK:**
1. **Right-click** in Hierarchy
2. **XR → OVR Camera Rig** (auto-creates full VR setup)
3. Done! Camera, controllers, hands all configured

**If using OpenXR:**
1. Create empty GameObject → "XR Origin"
2. Add **XR Origin** component
3. Add **Camera Offset** child
4. Add **Main Camera** as child of Camera Offset
5. Add **Tracked Pose Driver** to Main Camera

**Quick Test:**
- Should see left/right hand icons in inspector
- Camera should have "MainCamera" tag

---

## 🖐️ STEP 5: Update Project Settings for Quest

### Player Settings:

**File → Build Settings → Android → Player Settings:**

1. **Company & Product:**
   - Package Name: `com.yourname.companionquest`
   - Product Name: AR Companion Quest

2. **XR Settings:**
   - Stereo Rendering Mode: **Multiview**
   - **Remove** any ARCore references

3. **Other Settings:**
   - Minimum API Level: **Android 10.0 (API 29)** or higher
   - Scripting Backend: **IL2CPP**
   - Target Architectures: ✅ ARM64

4. **Quality Settings:**
   - **Edit → Project Settings → Quality**
   - Texture Quality: Medium or High
   - Anti Aliasing: 2x or 4x (for better VR clarity)

---

## 🎯 STEP 6: I'll Update These Scripts

**I will modify:**
1. ❌ Delete `HandGestureController.cs` (ARCore-based)
2. ✅ Create `QuestHandGestureController.cs` (Quest-based)
3. ✅ Update `JournalGestureOpener.cs` (use new Quest controller)
4. ✅ Update setup helper to use Quest components
5. ✅ Create Quest build guide

**You will:**
1. Install Meta XR SDK (Step 1)
2. Configure XR plugins (Step 2)
3. Add OVR Camera Rig (Step 4)
4. I'll handle all the code!

---

## 📝 WHAT CHANGES & WHAT STAYS

### ✅ STAYS THE SAME (No Changes Needed):
- ✅ All core gameplay scripts
- ✅ Inventory system
- ✅ Reward system
- ✅ Sound manager
- ✅ Companion controller
- ✅ Journal UI
- ✅ VFX systems
- ✅ Voice backend connection
- ✅ All animations

### 🔄 CHANGES TO QUEST:
- 🔄 Hand tracking (ARCore → Quest)
- 🔄 Camera setup (AR → VR)
- 🔄 XR plugin (ARCore → Oculus)
- 🔄 Build target (Phone → Quest headset)
- 🔄 Controls (Touch screen → VR controllers/hands)

**90% of your code stays exactly the same!**

---

## 🎮 QUEST CONTROLS

### Hand Tracking:
- **Pinch gesture** (thumb + index) → Open/Close Journal
- **Palm up** → Additional interactions

### Controller Fallback:
- **A button** → Open Journal
- **B button** → Close Journal
- **Grip** → Alternative interaction

### Debug (Editor):
- **J key** → Toggle Journal (still works!)
- **C/T/R keys** → Debug inventory

---

## ⏱️ CONVERSION TIME ESTIMATE

**Total Time:** ~30 minutes

1. Install Meta XR SDK: **10 minutes**
2. Configure XR settings: **5 minutes**
3. Setup camera rig: **3 minutes**
4. Wait for me to update scripts: **5 minutes**
5. Test in editor: **2 minutes**
6. Build to Quest: **5 minutes**

---

## 🚀 READY?

**Tell me when you've completed Steps 1-2 and I'll immediately:**

1. ✅ Create `QuestHandGestureController.cs`
2. ✅ Update all references to use Quest hand tracking
3. ✅ Create Quest build/export guide
4. ✅ Update all documentation for Quest
5. ✅ Remove all ARCore references

**Just say: "I've installed Meta XR SDK and configured XR Plugin Management"**

---

## 🎯 NEXT STEPS

1. **YOU:** Install Meta XR SDK (Step 1)
2. **YOU:** Configure XR plugins (Step 2)
3. **ME:** Update all hand tracking code
4. **ME:** Create Quest build guide
5. **TOGETHER:** Test and deploy to Quest!

**Ready to start? Begin with Step 1!** 🚀
