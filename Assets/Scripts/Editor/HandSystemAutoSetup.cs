using UnityEngine;
using UnityEditor;

public class HandSystemAutoSetup : EditorWindow
{
    [MenuItem("Tools/Hand System/Auto Setup")]
    public static void ShowWindow()
    {
        GetWindow<HandSystemAutoSetup>("Hand System Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("Hand System Auto Setup", EditorStyles.boldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox("This will automatically add hand gesture and glow components to your scene.", MessageType.Info);
        GUILayout.Space(10);

        if (GUILayout.Button("Setup Hand System Now", GUILayout.Height(40)))
        {
            SetupHandSystem();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Remove Hand System Components", GUILayout.Height(30)))
        {
            RemoveHandSystem();
        }
    }

    private static void SetupHandSystem()
    {
        GameObject targetObject = FindOrCreateTargetObject();
        
        if (targetObject == null)
        {
            EditorUtility.DisplayDialog("Error", "Could not find or create a suitable GameObject!", "OK");
            return;
        }

        bool anyAdded = false;

        if (targetObject.GetComponent<SimpleHandGestureController>() == null)
        {
            targetObject.AddComponent<SimpleHandGestureController>();
            Debug.Log("[HandSystemSetup] Added SimpleHandGestureController to " + targetObject.name);
            anyAdded = true;
        }

        if (targetObject.GetComponent<HandGlowController>() == null)
        {
            targetObject.AddComponent<HandGlowController>();
            Debug.Log("[HandSystemSetup] Added HandGlowController to " + targetObject.name);
            anyAdded = true;
        }

        if (targetObject.GetComponent<GestureVisualFeedback>() == null)
        {
            targetObject.AddComponent<GestureVisualFeedback>();
            Debug.Log("[HandSystemSetup] Added GestureVisualFeedback to " + targetObject.name);
            anyAdded = true;
        }

        JournalGestureOpener journalOpener = targetObject.GetComponent<JournalGestureOpener>();
        if (journalOpener == null)
        {
            journalOpener = FindObjectOfType<JournalGestureOpener>();
        }

        if (journalOpener != null)
        {
            SerializedObject so = new SerializedObject(journalOpener);
            SerializedProperty useSimpleProp = so.FindProperty("useSimpleGesture");
            SerializedProperty bypassProp = so.FindProperty("bypassStateCheck");
            
            if (useSimpleProp != null)
            {
                useSimpleProp.boolValue = true;
                Debug.Log("[HandSystemSetup] Enabled 'Use Simple Gesture' in JournalGestureOpener");
                anyAdded = true;
            }
            
            if (bypassProp != null)
            {
                bypassProp.boolValue = true;
                Debug.Log("[HandSystemSetup] Enabled 'Bypass State Check' for testing");
                anyAdded = true;
            }
            
            so.ApplyModifiedProperties();
        }

        if (anyAdded)
        {
            EditorUtility.SetDirty(targetObject);
            
            string message = "Hand System components added to: " + targetObject.name + 
                "\n\nComponents:\n✓ SimpleHandGestureController\n✓ HandGlowController\n✓ GestureVisualFeedback" +
                "\n\n⚠️ IMPORTANT:\n" +
                "• 'Bypass State Check' enabled for testing\n" +
                "• Press H key to test journal open/close\n" +
                "• Add OVRCameraRig for VR hand glow\n" +
                "• Disable bypass for production!";
            
            EditorUtility.DisplayDialog("Success!", message, "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Already Setup", 
                "All hand system components are already on " + targetObject.name, 
                "OK");
        }
    }

    private static GameObject FindOrCreateTargetObject()
    {
        GameObject found = GameObject.Find("GameManager");
        if (found != null) return found;

        found = GameObject.Find("AIManager");
        if (found != null) return found;

        found = GameObject.Find("XRRig");
        if (found != null) return found;

        GameObject newObj = new GameObject("HandSystemManager");
        Debug.Log("[HandSystemSetup] Created new HandSystemManager object");
        return newObj;
    }

    private static void RemoveHandSystem()
    {
        if (!EditorUtility.DisplayDialog("Remove Hand System", 
            "Are you sure you want to remove all hand system components?", 
            "Yes", "Cancel"))
        {
            return;
        }

        int removed = 0;

        SimpleHandGestureController[] gestureControllers = FindObjectsOfType<SimpleHandGestureController>();
        foreach (var comp in gestureControllers)
        {
            DestroyImmediate(comp);
            removed++;
        }

        HandGlowController[] glowControllers = FindObjectsOfType<HandGlowController>();
        foreach (var comp in glowControllers)
        {
            DestroyImmediate(comp);
            removed++;
        }

        GestureVisualFeedback[] feedbacks = FindObjectsOfType<GestureVisualFeedback>();
        foreach (var comp in feedbacks)
        {
            DestroyImmediate(comp);
            removed++;
        }

        Debug.Log($"[HandSystemSetup] Removed {removed} hand system components");
        EditorUtility.DisplayDialog("Removed", $"Removed {removed} hand system components", "OK");
    }
}
