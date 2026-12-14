using UnityEngine;
using UnityEngine.Audio;

// Plays the background music and the short sound effects.
// Two AudioSources: one loops the music, one plays effects with PlayOneShot
// (several effects can overlap on one source). Both go through the "Sound" AudioMixer,
// so Music and SFX volumes can be changed in one place (Window > Audio > Audio Mixer).
// Put it on the GameManager object.
//
// Browsers block sound until the user clicks once. Unity's WebGL player waits for that
// first click and then starts the music by itself, so nothing extra is needed here.
public class AudioManager : MonoBehaviour
{
    public AudioSource music;      // loop = on, clip = ambient_loop
    public AudioSource sfx;

    public AudioClip click;
    public AudioClip hover;
    public AudioClip cameraMove;   // smooth blend to a new view
    public AudioClip cctvSwitch;   // the fade-cut between two CCTV cameras

    void Start() => music.Play();

    public void PlayClick() => sfx.PlayOneShot(click);
    public void PlayHover() => sfx.PlayOneShot(hover, 0.5f);
    public void PlayCameraMove() => sfx.PlayOneShot(cameraMove, 0.6f);
    public void PlayCctvSwitch() => sfx.PlayOneShot(cctvSwitch, 0.7f);
}
