using UnityEngine;

// Aims a camera using two simple angles:
//   pitch = look up/down (positive looks down), yaw = turn left/right.
// If distance is above 0, the camera also circles its PARENT at that distance
// (used by the Zone prefab: the zone is the parent). At 0 it just turns in place (CCTV).
[ExecuteAlways]   // also runs in the editor, so you see the angle change live
public class ZoneCameraAngle : MonoBehaviour
{
    [Range(-89, 89)] public float pitch = 35f;
    [Range(-180, 180)] public float yaw = 0f;
    [Min(0)] public float distance = 0f;

    void OnValidate() => Apply();   // runs when you change a value in the Inspector
    void Awake() => Apply();        // runs when the game starts

    void Apply()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.rotation = rotation;

        // Step back from the parent along the view direction.
        if (distance > 0f && transform.parent != null)
            transform.position = transform.parent.position - rotation * Vector3.forward * distance;
    }
}
