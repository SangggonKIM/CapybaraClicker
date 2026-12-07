using System;

// 골드와 젬 잔액을 들고 늘리고 줄이는 재화 매니저
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private double _gold;
    private double _gem;

    // 골드나 젬이 바뀌면 구독자에게 알린다
    public event Action OnCurrencyChanged;

    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        // 0 이하는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다
        _gold += amount;

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
    }

    public void AddGem(double amount)
    {
        // 0 이하는 받지 않는다
        if (amount <= 0)
        {
            return;
        }

        // 젬을 더한다
        _gem += amount;

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGold(double amount)
    {
        // 음수이거나 골드가 모자라면 쓰지 않는다
        if (amount < 0 || _gold < amount)
        {
            return false;
        }

        // 골드를 뺀다
        _gold -= amount;

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public bool TrySpendGem(double amount)
    {
        // 음수이거나 젬이 모자라면 쓰지 않는다
        if (amount < 0 || _gem < amount)
        {
            return false;
        }

        // 젬을 뺀다
        _gem -= amount;

        // 재화가 바뀌었다고 알린다
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
