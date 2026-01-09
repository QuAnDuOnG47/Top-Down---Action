using UnityEngine;
using TMPro;

public class CoinManager : Singleton<CoinManager>
{
    private TMP_Text coinText;
    private int coinCount;
    const string COIN_COUNT_TEXT = "CoinText";

    public void UpdateCoin()
    {
        coinCount += 1;
        if(coinText == null)
        {
            coinText = GameObject.Find(COIN_COUNT_TEXT).GetComponent<TMP_Text>();
        }

        coinText.text = coinCount.ToString("D3");
    }

}
