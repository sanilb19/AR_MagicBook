# 🥽 Meta Quest Build & Deploy Guide

Complete guide to building and deploying your VR Companion Adventure to Meta Quest headsets.

---

## ⚡ QUICK BUILD (15 Minutes)

### Prerequisites:
- Meta Quest 2, 3, or Pro
- USB-C cable
- Meta Quest Developer account (free)
- Meta XR SDK installed

### Quick Steps:
1. Enable Developer Mode on Quest
2. Connect Quest via USB
3. Build Settings → Android → Build and Run
4. Put on headset and enjoy!

---

## 🔧 DETAILED BUILD PROCESS

### Step 1: Enable Developer Mode on Quest

#### A. Create Meta Developer Account:
1. Go to: https://developer.oculus.com/
2. Sign in with your Meta/Facebook account
3. Accept developer terms
4. Create organization (can use your name)

#### B. Enable Developer Mode:
1. Open **Meta Quest mobile app** on your phone
2. **Menu** → **Devices** → Select your Quest
3. **Developer Mode** toggle → **ON**
4. Headset will restart

**Verify:** You should see "Developer Mode" in headset settings

---

### Step 2: Connect Quest to PC

1. **Put on headset**
2. **Plug USB-C cable** into Quest and PC
3. **In headset:** Popup appears "Allow USB Debugging?"
4. **Select:** ✅ Always allow from this computer
5. Click **OK**

**Verify in Command Line/Terminal:**
```bash
adb devices
```
Should show:
```
List of devices attached
1WMHH8XXXX    device
```

---

### Step 3: Configure Build Settings

#### Open Build Settings:
**File → Build Settings**

#### Platform:
1. Select **Android**
2. Click **Switch Platform** (if not already Android)
3. Wait for reimport (~2-5 minutes)

#### Texture Compression:
- **ASTC** (best quality for Quest)

#### Run Device:
- Select your connected Quest from dropdown

---

### Step 4: Player Settings Configuration

Click **Player Settings** button in Build Settings.

#### A. Company & Product
**Player → Other Settings:**
- **Company Name:** Your name
- **Product Name:** VR Companion Adventure
- **Package Name:** `com.yourname.companionquest`
  - Must be unique!
  - Example: `com.johnsmith.vrcompanion`
- **Version:** `1.0`
- **Bundle Version Code:** `1`

#### B. Graphics & Rendering
**Player → Other Settings → Rendering:**
- **Color Space:** Linear (better VR quality)
- **Auto Graphics API:** ✅ Enabled
- **Multithreaded Rendering:** ✅ Enabled

#### C. XR Settings (CRITICAL!)
**Player → XR Settings:**
- **Stereo Rendering Mode:** **Multiview** (best Quest performance!)

#### D. Android Settings
**Player → Other Settings → Identification:**
- **Minimum API Level:** **Android 12.0 'S' (API Level 32)** ⚠️ REQUIRED by Meta XR!
- **Target API Level:** **Automatic (highest installed)**

**Player → Other Settings → Configuration:**
- **Scripting Backend:** **IL2CPP** ✅ (REQUIRED)
- **API Compatibility Level:** **.NET Standard 2.1**
- **Target Architectures:** 
  - ✅ **ARM64** (required for Quest)
  - ⬜ ARMv7 (not needed)

#### E. Quality Settings
**Edit → Project Settings → Quality:**
- **Anti Aliasing:** **4x Multi Sampling** (better VR clarity)
- **Texture Quality:** **Full Res**
- **Anisotropic Textures:** **Per Texture**
- **V Sync Count:** **Every V Blank**

---

### Step 5: XR Plugin Management (CRITICAL!)

**Edit → Project Settings → XR Plugin Management**

#### Android Tab Settings:
1. Click **Android** tab (Android icon)
2. ✅ **Oculus** (enable this!)
3. ⬜ ARCore (disable this if checked)

#### Oculus Settings:
1. Click **Oculus** in left panel
2. **Target Devices:**
   - ✅ Quest 2
   - ✅ Quest 3
   - ✅ Quest Pro
3. **Stereo Rendering Mode:** **Multiview**
4. **Hand Tracking Support:** **Controllers and Hands**
5. **Hand Tracking Frequency:** **High**
6. **Hand Tracking Version:** **V2.1** or latest
7. **Focus Aware:** ✅ Enabled
8. **Depth Submission:** ⬜ Disabled (unless using depth)

---

### Step 6: Add Scene to Build

**File → Build Settings → Scenes In Build:**

1. Click **Add Open Scenes**, or
2. Drag your main scene into the list
3. ✅ Ensure checkbox is checked
4. Scene should be at **index 0**

---

### Step 7: Build to Quest!

#### Option A: Build and Run (Recommended)
1. Click **Build and Run**
2. Choose location: `/Builds/QuestBuild/CompanionQuest.apk`
3. ⏱️ Wait for build (5-15 minutes first time)
4. App installs and launches automatically in headset!

#### Option B: Build Only
1. Click **Build**
2. Get `.apk` file
3. Install manually via SideQuest or ADB

---

## 🎮 TESTING IN QUEST

### After Launch:

1. **Put on headset**
2. **App should auto-launch**
3. **Grant permissions** if prompted

### Hand Tracking Test:
1. **Remove controllers** (put them down)
2. **Make pinch gesture** (thumb + index finger)
3. **Journal should open!**
4. **Pinch again** to close

### Controller Test (if hand tracking off):
1. **Hold controllers**
2. **Press A button** → Open journal
3. **Press B button** → Close journal

### Debug Controls (In Editor):
- **J key** → Toggle journal
- **P key** or **Space** → Simulate pinch
- **C/T/R keys** → Debug inventory

---

## 🐛 TROUBLESHOOTING

### Build Errors:

**"Unable to find Oculus package"**
- Install Meta XR All-in-One SDK from Asset Store
- Or enable Oculus in XR Plugin Management

**"IL2CPP error"**
- Install IL2CPP via Unity Hub
- Hub → Installs → Add Modules → Android Build Support (IL2CPP)

**"Gradle build failed"**
- Use Gradle bundled with Unity
- Edit → Preferences → External Tools → Use Gradle installed with Unity

**"Minimum API level"**
- Set to Android 12.0 (API 32) or higher
- Player Settings → Other Settings → Minimum API Level
- Or use Edit → Project Settings → Meta XR → "Fix All"

### Runtime Errors:

**App crashes on launch**
- Check Oculus plugin enabled
- Verify target devices selected (Quest 2/3/Pro)
- Check minimum API level

**Hand tracking not working**
- Enable in headset: Settings → Movement Tracking → Hand Tracking
- Check Oculus settings: Hand Tracking Support = Controllers and Hands
- Try removing controllers from tracking area

**No sound**
- Quest audio automatically works
- Check volume in headset
- Verify SoundManager component exists

**Performance issues**
- Lower quality settings
- Use Multiview stereo rendering
- Reduce particle count
- Optimize textures (ASTC compression)

**"OVRHand not found" error**
- Add OVR Camera Rig to scene
- Meta XR SDK must be imported
- Check QuestHandGestureController has OVR references

---

## 📦 QUEST-SPECIFIC OPTIMIZATIONS

### Performance:

1. **Fixed Foveated Rendering:**
   - Oculus settings → Fixed Foveated Rendering: High
   - Huge performance boost!

2. **Texture Compression:**
   - Use ASTC format
   - Import Settings → Override for Android → ASTC

3. **Polygon Count:**
   - Keep companion model under 10k triangles
   - Use LOD if needed

4. **Particle Systems:**
   - Limit max particles (100-200 max)
   - Use mobile-friendly shaders

5. **Lighting:**
   - Bake lighting where possible
   - Limit realtime lights (2-3 max)

### Quality Improvements:

1. **Anti-Aliasing:**
   - Use 4x MSAA minimum
   - Quest 3: Can use 8x

2. **Render Scale:**
   - OVR Manager → Eye Texture Resolution Scale: 1.2-1.5
   - Quest 3 can handle higher

3. **Refresh Rate:**
   - Quest 2: 72Hz or 90Hz
   - Quest 3: 90Hz or 120Hz
   - Set in OVR Manager

---

## 🎯 FINAL BUILD CHECKLIST

Before building:

- [ ] Meta XR SDK installed
- [ ] OVR Camera Rig in scene
- [ ] QuestHandGestureController on GameManager
- [ ] XR Plugin Management → Oculus enabled
- [ ] Hand tracking configured (Controllers and Hands)
- [ ] Stereo rendering: Multiview
- [ ] Package name is unique
- [ ] Minimum API: Android 10.0+
- [ ] Scripting Backend: IL2CPP
- [ ] ARM64 enabled
- [ ] Developer Mode enabled on Quest
- [ ] Quest connected via USB
- [ ] Scene added to build
- [ ] Tested in Unity Editor

---

## 📱 DISTRIBUTION OPTIONS

### Option 1: Sideload (Testing)
**Best for:** Development, testing, hackathon demos

**Tools:**
- **SideQuest:** https://sidequestvr.com/
- **ADB:** Command line install

**Steps:**
1. Build APK
2. Install via SideQuest or `adb install`
3. Launch from "Unknown Sources" in Quest

### Option 2: App Lab (Public Beta)
**Best for:** Public testing, early access

**Requirements:**
- Free to publish
- No approval needed
- Appears in store search

**Steps:**
1. Create developer account
2. Upload build to Meta dashboard
3. Publish to App Lab
4. Share link with testers

### Option 3: Meta Quest Store (Official)
**Best for:** Full release

**Requirements:**
- Meta developer account
- App review process (1-2 weeks)
- Quality standards must be met

**Steps:**
1. Build release APK
2. Submit to Meta for review
3. Wait for approval
4. Publish to store

---

## 🔑 SIGNING YOUR BUILD

### For Sideload Testing:
- Unity's debug keystore is fine
- No custom signing needed

### For App Lab / Store:
**Create Custom Keystore:**

1. **Player Settings → Publishing Settings**
2. ✅ **Custom Keystore**
3. **Keystore Manager → Create New:**
   - Path: `/Keys/QuestCompanion.keystore`
   - Password: (SAVE SECURELY!)
4. **Create Key Alias:**
   - Alias: `quest-companion-key`
   - Password: (SAVE SECURELY!)
   - Validity: 25+ years
   - Organization: Your company name

⚠️ **CRITICAL:** Back up keystore! Can't update app without it!

---

## 📊 BUILD SIZE

**Expected Sizes:**
- Debug Build: **200-300 MB**
- Release Build: **150-200 MB**
- Optimized: **100-150 MB**

**To Reduce Size:**
- Use texture compression (ASTC)
- Remove unused assets
- Strip engine code
- Use managed code stripping

---

## 🎮 QUEST DEVICE INFO

### Quest 2:
- Resolution: 1832x1920 per eye
- Refresh: 72Hz, 90Hz, 120Hz
- RAM: 6GB
- Recommended Target

### Quest 3:
- Resolution: 2064x2208 per eye
- Refresh: 90Hz, 120Hz
- RAM: 8GB
- Best Performance

### Quest Pro:
- Resolution: 1800x1920 per eye
- Refresh: 90Hz
- RAM: 12GB
- Premium Features

---

## ⚡ QUICK REFERENCE

### Build Command (ADB):
```bash
# Install APK
adb install -r CompanionQuest.apk

# View logs
adb logcat -s Unity

# Uninstall
adb uninstall com.yourname.companionquest

# Check connected devices
adb devices

# Wireless debugging (Quest 3)
adb tcpip 5555
adb connect QUEST_IP:5555
```

### Essential Settings:
```
Platform: Android
XR Plugin: Oculus ✅
Stereo Rendering: Multiview
Hand Tracking: Controllers and Hands
Min API: Android 12 (API 32) ⚠️ UPDATED!
Scripting: IL2CPP
Architecture: ARM64
Package: com.yourname.companionquest
```

---

## 🏆 HACKATHON BUILD TIPS

**For Quick Demo:**
1. Development Build: ✅ ON
2. Compression: LZ4
3. Build and Run
4. **Time:** 3-5 minutes

**For Final Submission:**
1. Development Build: ⬜ OFF
2. Code Stripping: High
3. Texture Compression: ASTC
4. Fixed Foveated Rendering: High
5. **Time:** 10-15 minutes

---

## ✅ SUCCESS CHECKLIST

**You know it worked when:**

- [ ] APK builds without errors
- [ ] App installs on Quest
- [ ] App appears in "Unknown Sources"
- [ ] VR environment loads
- [ ] Companion appears in world
- [ ] Hand tracking works (pinch gesture)
- [ ] Journal opens/closes
- [ ] UI buttons respond
- [ ] Sounds play
- [ ] VFX spawns
- [ ] No crashes or lag

---

## 🎓 LEARNING RESOURCES

**Official Docs:**
- Meta Quest Developer Center: https://developer.oculus.com/
- Unity XR Setup: https://docs.unity3d.com/Manual/xr_input.html
- OVR Documentation: https://developer.oculus.com/documentation/unity/

**Tutorials:**
- Meta Quest Development Guide: https://developer.oculus.com/documentation/unity/book-unity-gsg/
- Hand Tracking: https://developer.oculus.com/documentation/unity/unity-handtracking/

**Community:**
- Oculus Developer Forums: https://forums.oculusvr.com/
- Unity XR Forum: https://forum.unity.com/forums/xr.103/

---

**🎉 READY TO BUILD FOR QUEST!**

**First time?** Follow **Step 1-7** above!  
**Issues?** Check **TROUBLESHOOTING** section!  
**Need setup help?** See **QUEST_CONVERSION_GUIDE.md**!

**Good luck! 🚀🥽**
