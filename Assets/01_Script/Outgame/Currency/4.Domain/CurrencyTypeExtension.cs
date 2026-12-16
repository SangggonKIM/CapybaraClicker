// 재화 종류가 하드 커런시(바뀌면 바로 저장해야 하는 귀한 재화)인지 알려 주는 CurrencyType 확장 메서드 모음.

using System;

public static class CurrencyTypeExtension
{
    // 하드 커런시인지 돌려준다. 하드 커런시가 바뀌면 자동 저장을 기다리지 않고 바로 저장한다.
    public static bool IsHardCurrency(this CurrencyType type)
    {
        // 종류마다 직접 정한다. 새 종류를 추가하면 여기서 정하지 않는 한 예외가 나서 빠뜨리지 않게 된다
        switch (type)
        {
            case CurrencyType.Gold:
                return false;
            case CurrencyType.Gem:
                return true;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "하드 커런시인지 정해지지 않은 재화 종류입니다.");
        }
    }
}
