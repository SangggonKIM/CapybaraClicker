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
        // 골드를 더한다
        _gold += amount;
    }
}
