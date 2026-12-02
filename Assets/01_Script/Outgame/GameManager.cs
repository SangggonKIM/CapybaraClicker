using UnityEngine;

// 클릭 파워와 자동 파워를 들고 있는 게임 매니저
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    [SerializeField] private double _gold;
    [SerializeField] private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        // 음수는 받지 않는다
        if (amount <= 0) return;

        // 골드를 더한다
        _gold += amount;

        Debug.Log($"Gold: {_gold}");
    }

    public bool TrySpendGold(double amount)
    {
        // 음수이거나 골드가 모자라면 쓰지 않는다
        if (amount < 0 || _gold < amount)
        {
            return false;
        }

        return true;
    }
}