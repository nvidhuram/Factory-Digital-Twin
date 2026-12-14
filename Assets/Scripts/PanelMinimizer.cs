using System.Collections;
using UnityEngine;

// Minimise button for the side menu: the menu shrinks down into a small "Menu" button
// in the bottom-left corner, and grows back out of it when that button is clicked.
//
// Put it on the "Menu" object (the parent of all side panels). Its pivot sits on the
// restore button, so scaling the menu down makes it fly into that button.
// The animation is a coroutine, so nothing runs when nothing moves (no Update).
public class PanelMinimizer : MonoBehaviour
{
    public RectTransform menu;            // parent of the side panels
    public CanvasGroup menuGroup;         // to fade it and stop clicks while it is small
    public RectTransform restoreButton;   // the small "Menu" button
    public float duration = 0.35f;

    Coroutine running;

    public void Minimize() => Play(0f);
    public void Restore() => Play(1f);

    void Play(float target)
    {
        if (running != null) StopCoroutine(running);   // clicked again mid-way: continue from here
        running = StartCoroutine(Animate(target));
    }

    IEnumerator Animate(float target)
    {
        menuGroup.blocksRaycasts = false;
        if (target > 0) restoreButton.gameObject.SetActive(false);   // growing back: hide the small button

        float start = menu.localScale.x;   // the current size is our progress (0 = small, 1 = open)
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / duration)
        {
            SetSize(Mathf.Lerp(start, target, Mathf.SmoothStep(0, 1, t)));
            yield return null;   // wait one frame
        }
        SetSize(target);

        if (target > 0) menuGroup.blocksRaycasts = true;
        else
        {
            restoreButton.gameObject.SetActive(true);
            restoreButton.localScale = Vector3.one;
        }
        running = null;
    }

    void SetSize(float k)
    {
        menu.localScale = new Vector3(k, k, 1);
        menuGroup.alpha = k;
    }
}
