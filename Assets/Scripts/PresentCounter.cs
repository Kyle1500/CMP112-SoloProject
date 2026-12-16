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
    }
}
