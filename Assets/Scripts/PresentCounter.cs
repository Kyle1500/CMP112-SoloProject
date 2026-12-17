using UnityEngine;
using TMPro;

public class PresentCounter : MonoBehaviour
{
    // Audio Variables
    private AudioSource source;
    public AudioClip collectSound;

    public int presents = 0;
    public TMP_Text counterText;


    void Start()
    {
        source = GetComponent<AudioSource>();
        source.pitch = 0.8f;
    }

    public void AddPresent()
    {
        // Play collect sound
        source.PlayOneShot(collectSound, 1.0f);
        // Randomise pitch
        source.pitch = source.pitch + 0.05f;

        presents++;

        counterText.text = "" + presents + "/20";

        if (presents >= 20)
        {
            counterText.color = new Color32(255, 214, 42, 255);
        }
    }
}