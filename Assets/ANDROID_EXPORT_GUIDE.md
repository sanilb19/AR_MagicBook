# 📱 Android Export Guide - AR Companion Adventure

Complete guide to building and deploying your AR companion app to Android devices.

---

## ⚡ QUICK EXPORT (10 Minutes)

### Prerequisites:
- Android device with ARCore support
- USB cable
- Android SDK installed via Unity Hub

### Steps:

1. **File → Build Settings**
2. **Select Android** → Click **Switch Platform** (wait for reimport)
3. **Player Settings** (bottom left button)
4. Configure settings (see detailed section below)
5. **Build and Run** or **Build** only

---

## 🔧 DETAILED EXPORT PROCESS

### Step 1: Switch to Android Platform

1. **File → Build Settings**
2. Select **Android** from platform list
3. Click **Switch Platform**
4. ⏱️ Wait for Unity to reimport assets (2-5 minutes)

---

### Step 2: Configure Player Settings

Click **Player Settings** button in Build Settings window.

#### **A. Company & Product Settings**

**Player → Other Settings:**
- **Company Name:** Your name/company
- **Product Name:** AR Companion Adventure
- **Package Name:** `com.yourcompany.companionadventure`
  - Must be unique (reverse domain format)
  - Example: `com.johnsmith.companionadventure`
- **Version:** `1.0`
- **Bundle Version Code:** `1`

#### **B. Icons & Graphics**

**Player → Icon:**
- Assign app icons (optional)
- Default icon works fine for testing

#### **C. Minimum API Level**

**Player → Other Settings → Identification:**
- **Minimum API Level:** Android 7.0 'Nougat' (API Level 24) or higher
- **Target API Level:** Automatic (highest installed)

**Why?** ARCore requires Android 7.0+

#### **D. Scripting Backend**

**Player → Other Settings → Configuration:**
- **Scripting Backend:** IL2CPP ✅ (REQUIRED for ARM64)
- **Target Architectures:** 
  - ✅ ARM64 (required)
  - ⬜ ARMv7 (optional, for older devices)

**Why?** Google Play requires ARM64 support

#### **E. Graphics API**

**Player → Other Settings → Rendering:**
- **Auto Graphics API:** ✅ Enabled (recommended)
- Or manually: OpenGL ES 3.0 or Vulkan

---

### Step 3: Configure XR Plugin Management

This is **CRITICAL** for AR hand tracking!

1. **Edit → Project Settings → XR Plugin Management**

2. **Click Android tab** (Android icon)

3. **Enable:**
   - ✅ **ARCore** ← REQUIRED!

4. **Verify Settings:**
   - Click **ARCore** settings (if available)
   - Requirement: Optional or Required (set to Optional for wider compatibility)

---

### Step 4: Add Scenes to Build

**File → Build Settings → Scenes In Build:**

1. **Add Open Scenes** button, or
2. Drag `/Assets/VisionPilot/Scenes/VPDemoScene.unity` into list
3. ✅ Ensure checkbox is checked
4. Scene should be at index 0

---

### Step 5: Build Settings Configuration

**File → Build Settings:**

**Android Settings:**
- **Texture Compression:** Don't override (default)
- **Run Device:** Select your connected Android device
- **Development Build:** ✅ Check for debugging
  - **Script Debugging:** ✅ (optional, for remote debugging)
  - **Wait For Managed Debugger:** ⬜ (only if debugging)

---

### Step 6: Connect Android Device

#### Enable Developer Mode on Android:
1. **Settings → About Phone**
2. Tap **Build Number** 7 times
3. Developer options unlocked!

#### Enable USB Debugging:
1. **Settings → Developer Options**
2. Enable **USB Debugging** ✅
3. Enable **Install via USB** ✅ (if available)

#### Connect Device:
1. Plug USB cable into device
2. On device: Tap **Allow USB Debugging** prompt
3. In Unity: Device should appear in **Run Device** dropdown

**Verify:** Run `adb devices` in terminal/cmd to see device listed

---

### Step 7: Build!

**Option A: Build and Run (Recommended)**
1. Click **Build and Run**
2. Choose save location: `/Builds/AndroidBuild/CompanionAdventure.apk`
3. ⏱️ Wait for build (5-15 minutes first time)
4. App installs and launches automatically!

**Option B: Build Only**
1. Click **Build**
2. Choose save location
3. Get `.apk` file
4. Manually install later

---

## 🎮 TESTING ON DEVICE

### After Install:

1. **Grant Permissions:**
   - Camera permission (ARCore needs this!)
   - Tap **Allow** when prompted

2. **Test AR Tracking:**
   - Point camera at floor/table
   - AR session should start
   - Companion should appear

3. **Test Hand Tracking:**
   - Make pinch gesture (thumb + index finger)
   - Journal should open
   - **Note:** Hand tracking requires ARCore-compatible device!

4. **Test Controls:**
   - Touch UI buttons
   - Hear sounds (unmute device!)
   - See particle effects

---

## 🐛 TROUBLESHOOTING

### Build Errors:

**"Unable to list target platforms"**
- Install Android SDK via Unity Hub
- Tools → Preferences → External Tools → Android SDK path

**"CommandInvokationFailure: Gradle build failed"**
- Unity → Preferences → External Tools → Gradle
- Use **Gradle installed with Unity** (default)

**"IL2CPP error"**
- Install IL2CPP module via Unity Hub
- Hub → Installs → (your Unity version) → Add Modules → Android Build Support (IL2CPP)

### Runtime Errors:

**App crashes on launch**
- Check minimum API level (Android 7.0+)
- Verify ARCore plugin enabled
- Check Console logs

**Camera permission denied**
- Go to Android Settings → Apps → Your App → Permissions
- Enable Camera permission

**Hand tracking not working**
- Device may not support hand tracking
- Check ARCore supported devices list: https://developers.google.com/ar/devices
- Fallback: Use on-screen UI only

**No sound**
- Unmute device
- Check volume settings
- Verify FastUISounds folder exists

---

## 📦 FINAL BUILD CHECKLIST

Before building for demo/release:

- [ ] All compilation errors fixed
- [ ] Energy Shot prefab created and assigned
- [ ] Animator configured with animations
- [ ] Tested in Unity Editor (Play Mode)
- [ ] XR Plugin Management → ARCore enabled
- [ ] Scenes added to build
- [ ] Package name is unique
- [ ] Minimum API Level set (Android 7.0+)
- [ ] Scripting Backend: IL2CPP
- [ ] ARM64 architecture enabled
- [ ] Android device connected
- [ ] USB Debugging enabled on device

---

## 🚀 DISTRIBUTION OPTIONS

### Option 1: Direct Install (Testing)
- Send `.apk` file via email/cloud
- Install on device manually
- Enable "Install from Unknown Sources" on device

### Option 2: Google Play Store (Production)
**Requires:**
- Google Play Developer account ($25 one-time)
- Signed APK or AAB (Android App Bundle)
- Store listing (screenshots, description, etc.)

**Build AAB for Play Store:**
1. Build Settings → ✅ Build App Bundle (Google Play)
2. Player Settings → Publishing Settings → Create new keystore
3. Build → Generates `.aab` file
4. Upload to Play Console

### Option 3: TestFlight Alternative (Beta)
- Use Google Play Internal Testing
- Add testers by email
- Instant app updates for testers

---

## 🔑 SIGNING YOUR APP (For Release)

### Create Keystore (First Time Only):

**Player Settings → Publishing Settings:**

1. ✅ **Custom Keystore**
2. **Keystore Manager → Create New:**
   - **Path:** `/Keys/CompanionAdventure.keystore`
   - **Password:** (SAVE THIS SECURELY!)
3. **Create New Key Alias:**
   - **Alias:** companionadventure-key
   - **Password:** (SAVE THIS SECURELY!)
   - **Validity:** 25+ years
   - **Common Name:** Your name
   - **Organization:** Your company

⚠️ **CRITICAL:** Back up your keystore! If lost, you can NEVER update your app on Google Play!

---

## 📊 BUILD SIZE OPTIMIZATION

**To reduce APK size:**

1. **Player Settings → Other Settings → Optimization:**
   - Managed Stripping Level: Medium or High
   - Strip Engine Code: ✅ (if no issues)

2. **Build Settings:**
   - Compression Method: LZ4 or LZ4HC

3. **Texture Compression:**
   - Use ASTC for Android
   - Lower texture sizes

4. **Remove unused assets:**
   - Delete unused scenes
   - Remove demo assets

**Expected Size:**
- Debug Build: ~150-250 MB
- Release Build: ~100-150 MB
- With optimizations: ~50-100 MB

---

## 🎯 DEVICE REQUIREMENTS

**Minimum:**
- Android 7.0 Nougame (API 24)
- ARCore support (not all devices!)
- 2GB RAM
- OpenGL ES 3.0

**Recommended:**
- Android 9.0+ (API 28+)
- ARCore 1.9+
- 4GB+ RAM
- Snapdragon 6xx or better

**ARCore Support Check:**
- https://developers.google.com/ar/devices
- ~400+ devices supported worldwide

---

## ⚡ QUICK REFERENCE

### Build Command (If Using Command Line):
```bash
# List connected devices
adb devices

# Install APK manually
adb install path/to/CompanionAdventure.apk

# View logs
adb logcat -s Unity

# Uninstall
adb uninstall com.yourcompany.companionadventure
```

### Essential Player Settings:
```
Package Name: com.yourcompany.companionadventure
Min API Level: 24 (Android 7.0)
Target API: Automatic
Scripting Backend: IL2CPP
Architecture: ARM64
Graphics API: Auto
XR Plugin: ARCore ✅
```

---

## 🏆 HACKATHON BUILD TIPS

**For Quick Demo Build:**
1. Development Build: ✅ ON
2. Autoconnect Profiler: ⬜ OFF (faster build)
3. Compression: LZ4 (faster build)
4. Build and Run → instant deploy!

**For Final Submission:**
1. Development Build: ⬜ OFF
2. Compression: LZ4HC (smaller size)
3. Stripping Level: High
4. Build → polish the APK!

**Time Estimates:**
- First build: 10-15 minutes
- Subsequent builds: 3-5 minutes
- Development builds: 2-3 minutes

---

## 📱 TESTED DEVICES

**Confirmed Working:**
- Google Pixel 4/5/6/7/8 (Full hand tracking)
- Samsung Galaxy S10+ and newer
- OnePlus 7/8/9 series
- Xiaomi Mi 11 series

**Limited Support:**
- Older devices (ARCore but no hand tracking)
- Fall back to touch UI only

---

## 🎓 LEARNING RESOURCES

**Official Docs:**
- Unity Android Build: https://docs.unity3d.com/Manual/android-BuildProcess.html
- ARCore Setup: https://developers.google.com/ar/develop/unity-arf/getting-started-ar-foundation
- AR Foundation: https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@5.2/manual/index.html

**Troubleshooting:**
- ARCore Supported Devices: https://developers.google.com/ar/devices
- Android SDK Issues: https://developer.android.com/studio/intro/update

---

## ✅ SUCCESS CHECKLIST

**You know it worked when:**

- [ ] APK builds without errors
- [ ] App installs on device
- [ ] Camera permission granted
- [ ] AR session starts (floor tracking)
- [ ] Companion appears in AR
- [ ] Hand tracking detects pinch gesture
- [ ] Journal opens with sound
- [ ] UI buttons respond
- [ ] Rewards spawn with VFX
- [ ] App doesn't crash!

---

**🎉 READY TO EXPORT!**

**First time?** Follow the **QUICK EXPORT** section at the top!

**Issues?** Check the **TROUBLESHOOTING** section!

**For release?** See **SIGNING YOUR APP** section!

**Good luck! 🚀**
