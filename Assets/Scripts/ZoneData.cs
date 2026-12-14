using UnityEngine;

// Optional settings for a zone, saved as an asset (Create > Factory > Zone Data).
// Handy when several scenes share the same zone setup. If a Zone has no ZoneData,
// it uses the values typed on the Zone component instead.
[CreateAssetMenu(menuName = "Factory/Zone Data")]
public class ZoneData : ScriptableObject
{
    public string zoneName = "Assembly";
    public int capacity = 40;
}
