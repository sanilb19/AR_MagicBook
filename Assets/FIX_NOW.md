# ⚡ FIX YOUR BUILD ERRORS NOW! (2 Minutes)

## 🎯 QUICK FIXES:

---

## ✅ FIX #1: API Level (30 seconds)

### **EASIEST WAY:**
1. **Edit → Project Settings → Meta XR**
2. Click **"Fix All"** button
3. Done! ✅

### **Manual way (if needed):**
1. **Edit → Project Settings → Player**
2. Android tab → **Other Settings**
3. **Minimum API Level** → **Android 12 (API 32)**

---

## ✅ FIX #2: Remove Broken Package (90 seconds)

The `com.gamelovers.mcp-unity` package is corrupted and you don't need it!

### **Steps:**
1. **Close Unity completely**
2. Open your project folder
3. Go to `Packages/` folder
4. Open **manifest.json** in text editor
5. **DELETE this line:**
   ```json
   "com.gamelovers.mcp-unity": "https://github.com/CoderGamester/mcp-unity.git",
   ```
6. **Save** the file
7. **Reopen Unity**

---

## 🚀 THEN BUILD:

1. **File → Build Settings**
2. **Build and Run**
3. **Success!** 🎉

---

**Total time: 2 minutes!**

**See full details in:** `/Assets/QUEST_BUILD_FIXES.md`
