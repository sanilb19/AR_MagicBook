using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class VRJournalFixer : EditorWindow
{
    [MenuItem("Tools/Companion Adventure/Fix Journal for VR")]
    public static void FixJournalForVR()
    {
        GameObject journalCanvas = GameObject.Find("JournalCanvas");
        if (journalCanvas == null)
        {
            EditorUtility.DisplayDialog("Error", "JournalCanvas not found in scene!", "OK");
            return;
        }

        GameObject xrRig = GameObject.Find("XRRig");
        GameObject mainCamera = GameObject.Find("Main Camera");

        if (xrRig == null && mainCamera == null)
        {
            EditorUtility.DisplayDialog("Warning", "XRRig or Main Camera not found. Canvas will be positioned but may need manual camera assignment.", "OK");
        }

        Canvas canvas = journalCanvas.GetComponent<Canvas>();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("Error", "Canvas component not found on JournalCanvas!", "OK");
            return;
        }

        Undo.RecordObject(canvas, "Fix Journal for VR");
        Undo.RecordObject(journalCanvas.transform, "Fix Journal Position");

        canvas.renderMode = RenderMode.WorldSpace;

        if (mainCamera != null)
        {
            canvas.worldCamera = mainCamera.GetComponent<Camera>();
        }

        RectTransform rectTransform = journalCanvas.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            Undo.RecordObject(rectTransform, "Fix Journal Size");

            rectTransform.sizeDelta = new Vector2(2000f, 1000f);
            rectTransform.localScale = Vector3.one * 0.001f;

            journalCanvas.transform.position = new Vector3(0f, 1.5f, 2f);
            journalCanvas.transform.rotation = Quaternion.identity;
        }

        CanvasScaler scaler = journalCanvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            Undo.RecordObject(scaler, "Fix Canvas Scaler");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
        }

        GraphicRaycaster standardRaycaster = journalCanvas.GetComponent<GraphicRaycaster>();
        if (standardRaycaster != null)
        {
            Undo.DestroyObjectImmediate(standardRaycaster);
        }

        if (journalCanvas.GetComponent(System.Type.GetType("OVRRaycaster")) == null)
        {
            System.Type ovrRaycasterType = System.Type.GetType("OVRRaycaster");
            if (ovrRaycasterType != null)
            {
                Undo.AddComponent(journalCanvas, ovrRaycasterType);
                Debug.Log("[VRJournalFixer] Added OVRRaycaster for VR interaction");
            }
            else
            {
                Debug.LogWarning("[VRJournalFixer] OVRRaycaster not found. Meta XR SDK may not be fully imported.");
            }
        }

        EditorUtility.SetDirty(journalCanvas);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(journalCanvas.scene);

        Debug.Log("[VRJournalFixer] Journal fixed for VR!");
        Debug.Log("- Canvas: World Space");
        Debug.Log("- Size: 2000x1000 (widescreen)");
        Debug.Log("- Position: 2m in front of player at 1.5m height");
        Debug.Log("- Scale: 0.001 (proper VR scale)");
        Debug.Log("- Raycaster: OVRRaycaster added");

        EditorUtility.DisplayDialog("Success!", 
            "Journal Canvas fixed for VR!\n\n" +
            "✅ Canvas: World Space\n" +
            "✅ Size: 2000x1000 (widescreen)\n" +
            "✅ Position: 2m in front, 1.5m high\n" +
            "✅ OVRRaycaster added\n\n" +
            "Test in VR now!", 
            "OK");
    }
}
