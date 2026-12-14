using UnityEngine;

// Settings + (dummy) info for a zone, saved as an asset.
// Easiest way to make one: select a Zone and press "Create Zone Data" in its Inspector.
[CreateAssetMenu(menuName = "Factory/Zone Data")]
public class ZoneData : ScriptableObject
{
    public string zoneName = "Assembly";
    public int capacity = 40;
    public string supervisor = "J. Doe";
    public string shift = "06:00 - 14:00";
    public float areaSquareMetres = 300f;
    public string createdDate = "2026-01-01";
    public string lastSafetyInspection = "2026-01-01";

    public string Summary() =>
        $"Supervisor: {supervisor}\nShift: {shift}\nArea: {areaSquareMetres:0} m²\n" +
        $"Last safety check: {lastSafetyInspection}";
}
