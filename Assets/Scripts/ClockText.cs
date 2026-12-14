using System;
using UnityEngine;
using TMPro;

// The top bar clock: time on this text, date on an optional second text.
// Updates once a second, not every frame.
[RequireComponent(typeof(TMP_Text))]
public class ClockText : MonoBehaviour
{
    public TMP_Text dateText;   // optional, e.g. "SUN 14 DEC 2026"

    TMP_Text timeText;

    void Awake() => timeText = GetComponent<TMP_Text>();
    void OnEnable() => InvokeRepeating(nameof(Tick), 0f, 1f);
    void OnDisable() => CancelInvoke(nameof(Tick));

    void Tick()
    {
        DateTime now = DateTime.Now;
        timeText.text = now.ToString("HH:mm:ss");
        if (dateText) dateText.text = now.ToString("ddd d MMM yyyy").ToUpper();
    }
}
