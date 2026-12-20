using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    public Text coins;

    public void OnCoinCollected(int count)
    {
        coins.text = count.ToString();
    }
}
