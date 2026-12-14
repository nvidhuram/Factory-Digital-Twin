using System;
using UnityEditor;
using UnityEngine;

// Editor-only helpers (anything in an "Editor" folder is left out of the game build).
// Creates a CameraData / ZoneData asset for a scene object, fills it with today's date and
// dummy values, and plugs it into the object's Data field.
public static class DataAssetUtility
{
    const string Folder = "Assets/Data";
    static readonly string[] CameraModels = { "DomeCam 4K", "BulletCam Pro", "PTZ-360 X2", "ThermalEye T5" };
    static readonly string[] Resolutions = { "1920x1080", "2560x1440", "3840x2160" };
    static readonly string[] Supervisors = { "A. Kumar", "M. Rossi", "S. Chen", "L. Novak", "R. Silva" };
    static readonly string[] Shifts = { "06:00 - 14:00", "14:00 - 22:00", "22:00 - 06:00" };

    static string Today => DateTime.Now.ToString("yyyy-MM-dd");

    public static CameraData CreateCameraData(CctvPoint camera)
    {
        var data = CreateAsset<CameraData>("Camera_" + camera.cameraId);
        data.cameraId = camera.cameraId;
        FillDummy(data);
        Assign(camera, data, () => camera.data = data);
        Rename(camera.gameObject, camera.cameraId);
        return data;
    }

    public static ZoneData CreateZoneData(Zone zone)
    {
        var data = CreateAsset<ZoneData>("Zone_" + zone.zoneName);
        data.zoneName = zone.zoneName;
        data.capacity = zone.capacity;
        FillDummy(data);
        Assign(zone, data, () => zone.data = data);
        Rename(zone.gameObject, zone.zoneName);
        return data;
    }

    // Dummy device info: today's date + random-looking but realistic values.
    public static void FillDummy(CameraData data)
    {
        data.model = Pick(CameraModels);
        data.resolution = Pick(Resolutions);
        data.firmwareVersion = $"v{UnityEngine.Random.Range(2, 5)}.{UnityEngine.Random.Range(0, 10)}.{UnityEngine.Random.Range(0, 20)}";
        data.installedDate = Today;
        data.lastSoftwareUpdate = Today;
        EditorUtility.SetDirty(data);   // tell Unity the asset changed so it gets saved
    }

    public static void FillDummy(ZoneData data)
    {
        data.supervisor = Pick(Supervisors);
        data.shift = Pick(Shifts);
        data.areaSquareMetres = UnityEngine.Random.Range(8, 40) * 25;
        data.createdDate = Today;
        data.lastSafetyInspection = Today;
        EditorUtility.SetDirty(data);
    }

    // Make a new asset in Assets/Data. If the name is taken, Unity adds " 1", " 2"...
    static T CreateAsset<T>(string name) where T : ScriptableObject
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "Data");
        var asset = ScriptableObject.CreateInstance<T>();
        string path = AssetDatabase.GenerateUniqueAssetPath($"{Folder}/{name}.asset");
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    // "New area..." in a camera's Area dropdown: a new CameraArea in Assets/Data/Areas,
    // flashed in the Project window so you can rename it and set its display name.
    public static CameraArea CreateCameraArea()
    {
        const string areas = Folder + "/Areas";
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "Data");
        if (!AssetDatabase.IsValidFolder(areas)) AssetDatabase.CreateFolder(Folder, "Areas");
        var area = ScriptableObject.CreateInstance<CameraArea>();
        area.sortOrder = AssetDatabase.FindAssets("t:CameraArea").Length;   // goes after the existing ones
        AssetDatabase.CreateAsset(area, AssetDatabase.GenerateUniqueAssetPath(areas + "/New Area.asset"));
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(area);   // flash it in the Project window
        return area;
    }

    // Put the asset in the component's Data field, with Undo (Ctrl+Z) and saving handled.
    static void Assign(Component owner, ScriptableObject data, Action setField)
    {
        Undo.RecordObject(owner, "Assign " + data.name);
        setField();
        EditorUtility.SetDirty(owner);
        PrefabUtility.RecordPrefabInstancePropertyModifications(owner);   // keep it on prefab instances
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(data);   // flash the new asset in the Project window
    }

    // Rename the GameObject (e.g. "CCTV Camera" -> "CAM_05") so the Hierarchy matches the id. Undo works.
    static void Rename(GameObject go, string newName)
    {
        Undo.RecordObject(go, "Rename " + newName);
        go.name = newName;
        EditorUtility.SetDirty(go);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go);
    }

    static string Pick(string[] options) => options[UnityEngine.Random.Range(0, options.Length)];
}
