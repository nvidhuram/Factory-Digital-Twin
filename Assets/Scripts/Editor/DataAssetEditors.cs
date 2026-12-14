using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Adds a "Create ... Data" button under the normal Inspector of CctvPoint and Zone.
// Works with several objects selected at once.
// CctvPoint also gets an "Area" dropdown listing every CameraArea asset in the project.

[CustomEditor(typeof(CctvPoint)), CanEditMultipleObjects]
public class CctvPointEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject, "area");   // the usual fields, except area
        AreaDropdown(serializedObject.FindProperty("area"));
        serializedObject.ApplyModifiedProperties();          // saves the change, with Undo

        EditorGUILayout.Space();
        if (GUILayout.Button("Create Camera Data", GUILayout.Height(28)))
            foreach (Object t in targets) DataAssetUtility.CreateCameraData((CctvPoint)t);
    }

    // Popup: Unassigned, every CameraArea asset (by sort order), and "New area..." at the end.
    static void AreaDropdown(SerializedProperty area)
    {
        var areas = new List<CameraArea>();
        foreach (string guid in AssetDatabase.FindAssets("t:CameraArea"))
            areas.Add(AssetDatabase.LoadAssetAtPath<CameraArea>(AssetDatabase.GUIDToAssetPath(guid)));
        areas.Sort((a, b) => a.sortOrder.CompareTo(b.sortOrder));

        var names = new List<string> { "Unassigned" };
        foreach (CameraArea a in areas) names.Add(a.displayName);
        names.Add("New area...");

        int current = areas.IndexOf(area.objectReferenceValue as CameraArea) + 1;   // -1 + 1 = 0 = Unassigned
        EditorGUI.showMixedValue = area.hasMultipleDifferentValues;   // several cameras selected, different areas
        int picked = EditorGUILayout.Popup("Area", current, names.ToArray());
        EditorGUI.showMixedValue = false;
        if (picked == current) return;

        if (picked == names.Count - 1) area.objectReferenceValue = DataAssetUtility.CreateCameraArea();
        else area.objectReferenceValue = picked == 0 ? null : areas[picked - 1];
    }
}

[CustomEditor(typeof(Zone)), CanEditMultipleObjects]
public class ZoneEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        if (GUILayout.Button("Create Zone Data", GUILayout.Height(28)))
            foreach (Object t in targets) DataAssetUtility.CreateZoneData((Zone)t);
    }
}
