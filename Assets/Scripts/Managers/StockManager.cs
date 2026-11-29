using System;
using UnityEngine;

public class StockManager : MonoBehaviour
{
    [SerializeField] private StockData stockData = new();

    private Action onStockDataChanged;

    public IReadableStockData StockData => stockData;

    public void AddCurrency(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("StockManager.AddCurrency에는 0 이상의 수량만 전달할 수 있습니다.");
            return;
        }

        int addedCurrency = (int)Math.Min((long)stockData.currency + amount, int.MaxValue);
        GameManager.Instance.PlayerData.earnedCurrency += amount;
        SetCurrency(addedCurrency);
    }

    public bool CanConsumeCurrency(int amount)
    {
        return amount >= 0 && stockData.currency >= amount;
    }

    public bool TryConsumeCurrency(int amount)
    {
        if (!CanConsumeCurrency(amount))
            return false;

        SetCurrency(stockData.currency - amount);
        return true;
    }

    private void SetCurrency(int amount)
    {
        int clampedAmount = Mathf.Max(0, amount);
        if (stockData.currency == clampedAmount)
            return;

        stockData.currency = clampedAmount;
        NotifyStockDataChanged();
    }

    public void AddDiamond(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("StockManager.AddDiamond에는 0 이상의 수량만 전달할 수 있습니다.");
            return;
        }

        int addedDiamond = (int)Math.Min((long)stockData.diamond + amount, int.MaxValue);
        SetDiamond(addedDiamond);
    }

    public bool CanConsumeDiamond(int amount)
    {
        return amount >= 0 && stockData.diamond >= amount;
    }

    public bool TryConsumeDiamond(int amount)
    {
        if (!CanConsumeDiamond(amount))
            return false;

        SetDiamond(stockData.diamond - amount);
        return true;
    }

    private void SetDiamond(int amount)
    {
        int clampedAmount = Mathf.Max(0, amount);
        if (stockData.diamond == clampedAmount)
            return;

        stockData.diamond = clampedAmount;
        NotifyStockDataChanged();
    }

    public bool CanConsumeCost(int currencyPrice, int diamondPrice)
    {
        return CanConsumeCurrency(currencyPrice) && CanConsumeDiamond(diamondPrice);
    }

    public bool TryConsumeCost(int currencyPrice, int diamondPrice)
    {
        if (!CanConsumeCost(currencyPrice, diamondPrice))
            return false;

        stockData.currency -= currencyPrice;
        stockData.diamond -= diamondPrice;
        if (currencyPrice != 0 || diamondPrice != 0)
            NotifyStockDataChanged();

        return true;
    }

    public StockSaveData CreateStockSaveData()
    {
        return new StockSaveData
        {
            currency = stockData.currency,
            diamond = stockData.diamond
        };
    }

    public void LoadStockSaveData(StockSaveData saveData)
    {
        stockData = new StockData();
        if (saveData != null)
        {
            stockData.currency = Mathf.Max(0, saveData.currency);
            stockData.diamond = Mathf.Max(0, saveData.diamond);
        }

        NotifyStockDataChanged();
    }

    public void ResetStockSaveData()
    {
        stockData = new StockData();
        NotifyStockDataChanged();
    }

    public void SubscribeStockDataChange(Action callback)
    {
        onStockDataChanged += callback;
    }

    public void UnsubscribeStockDataChange(Action callback)
    {
        onStockDataChanged -= callback;
    }

    private void NotifyStockDataChanged()
    {
        onStockDataChanged?.Invoke();
    }
}
