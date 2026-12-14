using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Put it next to a Button: hover and click sounds, no code needed per button.
// The UI builder adds it to every button and to the MenuButton prefab.
[RequireComponent(typeof(Button))]
public class UISound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    AudioManager audioManager;
    Button button;

    void Awake()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
        button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (audioManager && button.interactable) audioManager.PlayHover();
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (audioManager && button.interactable) audioManager.PlayClick();
    }
}
