// 서버와 주고 받을 플레이어(유저) 데이터 클래스

using System.Collections.Generic;

// 파이어베이스 뒤끝은 데이터의 1mb이상이면 과금이 4배
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new();
    public Dictionary<UpgradeType, double> upgrades = new();
}