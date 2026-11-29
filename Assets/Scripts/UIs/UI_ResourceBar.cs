using TMPro;
using UnityEngine;

public sealed class UI_ResourceBar : MonoBehaviour
{
    private StockManager stockManager;
    private TextMeshProUGUI currencyText;
    private TextMeshProUGUI diamondText;

    private void Start()
    {
        currencyText = transform.Find("Currency/AmountText").GetComponent<TextMeshProUGUI>();
        diamondText = transform.Find("Diamond/AmountText").GetComponent<TextMeshProUGUI>();
        stockManager = GameManager.Instance.StockManager;
        stockManager.SubscribeStockDataChange(Refresh);
        Refresh();
    }

    private void Refresh()
    {
        IReadableStockData data = stockManager.StockData;
        currencyText.text = data.Currency.ToString("N0");
        diamondText.text = data.Diamond.ToString("N0");
    }

    private void OnDestroy()
    {
        stockManager.UnsubscribeStockDataChange(Refresh);
    }
}
