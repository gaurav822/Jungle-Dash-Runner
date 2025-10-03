using UnityEngine;
using TMPro;

public class CoinCollectableControl : MonoBehaviour
{
    public static int cointCount;
    public GameObject coinCountDisplay;
    public GameObject coinEndDisplay;
    // Update is called once per frame
    void Update()
    {

        coinCountDisplay.GetComponent<TextMeshProUGUI>().text = "" + cointCount;
        coinEndDisplay.GetComponent<TextMeshProUGUI>().text = "" + cointCount;

    }
}
