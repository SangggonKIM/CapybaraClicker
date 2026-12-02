using System;
using UnityEngine;

// 클릭 파워와 자동 파워, 골드와 젬을 들고 있는 게임 매니저
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    [SerializeField] private double _gold;
    [SerializeField] private double _gem;

    // 골드나 젬이 바뀌면 구독자에게 알린다
    public event Action OnCurrencyChanged;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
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
        Debug.Log($"Gold: {_gold}");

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
}
