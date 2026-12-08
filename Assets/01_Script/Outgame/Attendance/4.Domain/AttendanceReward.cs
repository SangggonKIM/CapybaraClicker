using System;
using UnityEngine;

// 출석 칸 하나의 보상(재화 종류 + 금액)을 담는 기획 값. 쓸 때 Currency로 바꾼다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // 보상으로 주는 재화 종류
    public CurrencyType CurrencyType => _currencyType;

    // 보상 금액
    public double Amount => _amount;

    // 보상을 Currency로 바꾼다. 종류와 금액이 잘못되면 Currency 생성자가 예외를 던진다.
    public Currency ToCurrency()
    {
        // 검증은 Currency 생성자에 맡기고 그대로 만든다
        return new Currency(_currencyType, _amount);
    }
}
