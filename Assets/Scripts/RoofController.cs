using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

// Plays the roof Timeline forwards (open) or backwards (close).
// Timeline cannot play backwards by itself, so a coroutine moves its time for us.
// The coroutine only runs while the roof is moving, so it costs nothing when idle.
// Put it on Roof_Control, next to the PlayableDirector.
public class RoofController : MonoBehaviour
{
    public PlayableDirector director;   // plays the "roof lift" Timeline
    public GameObject lightSwitch;      // parent object of all interior lights

    Coroutine moving;   // the running animation, so we can stop it if the direction changes

    void Start()
    {
        director.RebuildGraph();   // make sure the Timeline is ready to be sampled
        director.time = 0;         // 0 = roof closed
        director.Evaluate();       // apply that pose right now
        lightSwitch.SetActive(false);
    }

    public void Open()
    {
        lightSwitch.SetActive(true);   // lights come on as the roof lifts
        MoveTo(director.duration);
    }

    public void Close()
    {
        MoveTo(0);
    }

    void MoveTo(double targetTime)
    {
        if (moving != null) StopCoroutine(moving);   // e.g. Home pressed while still opening
        moving = StartCoroutine(Animate(targetTime));
    }

    // Runs one step per frame until the Timeline reaches targetTime.
    IEnumerator Animate(double targetTime)
    {
        int direction = targetTime > director.time ? 1 : -1;

        while (director.time != targetTime)
        {
            double t = director.time + direction * Time.deltaTime;
            // Don't overshoot the target.
            director.time = direction > 0 ? System.Math.Min(t, targetTime) : System.Math.Max(t, targetTime);
            director.Evaluate();   // show the roof at this time
            yield return null;     // wait one frame
        }

        if (targetTime == 0) lightSwitch.SetActive(false);   // roof shut: lights off
        moving = null;
    }
}
