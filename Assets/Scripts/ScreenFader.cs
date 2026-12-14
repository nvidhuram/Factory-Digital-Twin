using System;
using System.Collections;
using UnityEngine;

// A black full-screen image behind the UI panels, used to switch between CCTV cameras
// like a real CCTV system: fade to black, cut to the new camera, fade back in.
// The panels stay visible because the black image sits behind them in the Canvas.
// Put it on the "ScreenFade" object (black Image + CanvasGroup).
public class ScreenFader : MonoBehaviour
{
    public CanvasGroup group;      // its alpha: 0 = invisible, 1 = fully black
    public float fadeTime = 0.2f;  // each way

    Coroutine running;

    // Fade out, run atBlack (switch the camera) while the screen is black, fade back in.
    // Clicking again mid-fade cancels the old switch and continues from the current darkness.
    public void FadeThrough(Action atBlack)
    {
        Stop();
        running = StartCoroutine(Run(atBlack));
    }

    // Cancel any fade and go back to clear (used when we leave CCTV mid-fade).
    public void Clear()
    {
        Stop();
        if (group.alpha > 0) running = StartCoroutine(Fade(0));
    }

    void Stop()
    {
        if (running != null) StopCoroutine(running);
        running = null;
    }

    IEnumerator Run(Action atBlack)
    {
        yield return Fade(1);
        atBlack();
        yield return null;   // one frame so Cinemachine has cut to the new camera before we fade in
        yield return Fade(0);
        running = null;
    }

    IEnumerator Fade(float target)
    {
        float start = group.alpha;
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / fadeTime)
        {
            group.alpha = Mathf.Lerp(start, target, t);
            yield return null;
        }
        group.alpha = target;
    }
}
