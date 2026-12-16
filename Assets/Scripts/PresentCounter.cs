using UnityEngine;
using TMPro;

public class PresentCounter : MonoBehaviour
{
    public int presents = 0;
    public TMP_Text counterText;

    public void AddPresent()
    {
        presents++;
        counterText.text = "" + presents + "/20";

        if (presents >= 20)
        {
            counterText.color = new Color32(255, 214, 42, 255);
        }
    }
}
