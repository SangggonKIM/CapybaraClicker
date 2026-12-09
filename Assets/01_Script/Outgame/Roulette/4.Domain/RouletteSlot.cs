using System;
using UnityEngine;

// 룰렛 칸 하나의 기획 값(보상 타입, 갯수, 가중치). 쓸 때 Currency로 바꾼다.
[Serializable]
public class RouletteSlot
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private int _amount;
    [SerializeField] private int _weight;

    // Inspector와 직렬화가 쓰는 빈 생성자
    public RouletteSlot()
    {
    }

    // 테스트와 코드에서 값을 바로 넣어 만든다. 값 검사는 RouletteTableSO.Validate가 맡는다.
    public RouletteSlot(CurrencyType currencyType, int amount, int weight)
    {
        _currencyType = currencyType;
        _amount = amount;
        _weight = weight;
    }

    // 보상으로 주는 재화 종류
    public CurrencyType CurrencyType => _currencyType;

    // 보상 갯수 (1 이상이어야 올바른 칸)
    public int Amount => _amount;

    // 뽑힐 가중치 (0 이상이어야 올바른 칸. 0이면 뽑히지 않는다)
    public int Weight => _weight;

    // 보상을 Currency로 바꾼다. 종류와 갯수가 잘못되면 Currency 생성자가 예외를 던진다.
    public Currency ToCurrency()
    {
        // 검증은 Currency 생성자에 맡기고 그대로 만든다
        return new Currency(_currencyType, _amount);
    }
}
