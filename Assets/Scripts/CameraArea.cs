using UnityEngine;

// One area of the factory that CCTV cameras can belong to (Warehouse, Entrance...).
// One asset per area, in Assets/Data/Areas. Make a new one with
// right-click > Create > Factory > Camera Area, and it appears in every camera's Area dropdown.
[CreateAssetMenu(menuName = "Factory/Camera Area")]
public class CameraArea : ScriptableObject
{
    public string displayName = "New Area";
    [Tooltip("Lower numbers are listed first in the camera list.")]
    public int sortOrder;
    [Tooltip("Optional, for later.")]
    public Sprite icon;
}
