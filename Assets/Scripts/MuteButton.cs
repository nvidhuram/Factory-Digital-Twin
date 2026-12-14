using UnityEngine;
using UnityEngine.UI;

// Speaker button in the top bar: mutes / unmutes every sound in the app.
// AudioListener.volume is the master volume of the whole game (music + effects).
// The choice is saved with PlayerPrefs, so it is remembered next time.
public class MuteButton : MonoBehaviour
{
    public Image icon;
    public Sprite soundOn;
    public Sprite soundOff;

    const string Key = "muted";

    void Start() => Apply(PlayerPrefs.GetInt(Key, 0) == 1);

    // Hooked to the button's On Click.
    public void Toggle()
    {
        bool muted = AudioListener.volume > 0f;   // currently audible -> mute it
        PlayerPrefs.SetInt(Key, muted ? 1 : 0);
        Apply(muted);
    }

    void Apply(bool muted)
    {
        AudioListener.volume = muted ? 0f : 1f;
        icon.sprite = muted ? soundOff : soundOn;
    }
}
