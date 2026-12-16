using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();


    // 재화 저장/불러오기
    // 업그레이트 레벨 저장/불러오기

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        Debug.Log("저장");

        _data.currencies[currency.Type] = currency.Amount;
    }

    public int LoadLevel(UpgradeType type)
    {
        return (int)_data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        Debug.Log("저장");

        _data.upgrades[type] = level;
    }
}
